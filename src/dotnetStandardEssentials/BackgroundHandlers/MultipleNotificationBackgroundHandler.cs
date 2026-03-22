using DotNetStandardEssentials.BackgroundHandlers;
using DotNetStandardEssentials.Notifications;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetStandardEssentials
{
    /// <summary>
    /// Background handler class to support collection of notifications 
    /// displayed on UI.
    /// </summary>
    public class MultipleNotificationBackgroundHandler : IMultipleNotificationBackgroundHandler
    {
        #region Constants
        private const string DefaultNotification = "";

        #endregion
        
        #region Fields
        private readonly IMessenger _messenger;
        private readonly ILogger _logger;
        private readonly IMultipleNotificationsHandler _notificationHandler;
        private IEnumerable<GeneralMessage> _notifications => _notificationHandler.Notifications;
        private Dictionary<string, DateTime> _errorTimestamps = new Dictionary<string, DateTime>();
        private static readonly TimeSpan DefaultControlledNotifyDelay = TimeSpan.FromSeconds(10.0);

        #endregion

        #region Properties
        /// <summary>
        /// Property to show that system startup is completed
        /// </summary>
        public bool IsStartupFinished { get; set; } = false;

        /// <summary>
        /// Redirect messages from startup to log instead of UI and log
        /// </summary>
        public bool BuildMessagesLogOnly { get; set; } = false;

        /// <summary>
        /// Property stating if this instance has any notifications
        /// </summary>
        public bool HasNotifications => _notifications.Any();

        /// <summary>
        /// Currently displayed notification
        /// </summary>
        public string CurrentNotification { get; private set; } = DefaultNotification;

        /// <summary>
        /// Current Notification index
        /// </summary>
        private int notificationIndex = -1;
        public int NotificationIndex
        {
            get { return notificationIndex; }
            set
            {
                if (notificationIndex != value)
                {
                    notificationIndex = value;
                    _messenger.Send(new UpdateViewMessage());
                }
            }
        }

        /// <summary>
        /// Number of Notifications in instance/>
        /// </summary>
        public int NotificationCount => _notifications.Count();

        #endregion

        #region Services
        public ILogger Logger => _logger;

        public List<GeneralMessage> Notifications => throw new NotImplementedException();
        #endregion
        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="messenger">Instance of IMessenger</param>
        /// <param name="notificationHandler">Instance of INotificationHandler</param>
        public MultipleNotificationBackgroundHandler(IMessenger messenger
            , IMultipleNotificationsHandler notificationHandler
            , ILogger logger)
        {
            _messenger = messenger;
            _notificationHandler = notificationHandler;
            _logger = logger;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Register message using underlying <see cref="IMessenger"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="recipient">Object registering</param>
        /// <param name="action">Action registering to</param>
        public void RegisterMessage<T>(object recipient, Action<T> action)
        {
            _messenger.Register(recipient, action);
        }

        /// <summary>
        /// Send message using underlying <see cref="IMessenger"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="recipient">Message object</param>
        /// <param name="action">Action registering to</param>
        public void SendMessage<T>(T message, object context)
        {
            _messenger.Send(message, context);
        }

        public void SendMessage<T>(T message)
        {
            _messenger.Send(message);
        }

        public void UnregisterMessages(object recipient)
        {
            _messenger.Unregister(recipient);
        }

        public void Trace(string message)
        {
            _logger.Trace(message);
        }

        public void Debug(string message)
        {
            _logger.Debug(message);
        }

        public void Info(string message)
        {
            _logger.Info(message);
        }


        public void Warn(string message)
        {
            _logger.Warn(message);
        }

        public void Error(string message)
        {
            _logger.Error(message);
        }

        public void Error(Exception? exception, string? message = null)
        {
            _logger.Error(exception, message);
        }


        #endregion

        #region NotificationHandler Methods
        public void Notify(string message)
        {
            GeneralMessage logMessage = new GeneralMessage(message, GeneralMessageType.Info);
            Notify(logMessage);
        }



        public void Notify(Exception exception)
        {
            string message = exception.Message;
            Notify(message);
        }


        public void Notify(GeneralMessage logMessage)
        {
            try
            {
                if (!BuildMessagesLogOnly || (BuildMessagesLogOnly && IsStartupFinished))
                {
                    if (logMessage.MessageType != GeneralMessageType.Info)
                    {
                        _notificationHandler.AddNotification(logMessage);
                    }
                }

                if (!IsStartupFinished)
                {
                    _messenger.Send(new NotifyBuildMessage(logMessage));
                }

                _messenger.Send(new NotifyMessage(logMessage));
                ProcessNotification();
            }
            catch(Exception ex)
            {
                Error(ex);
            }
            
        }

        public void ControlledNotify(string message
            , GeneralMessageType messageType
            , TimeSpan? notifyDelay = null)
        {
            DateTime now = DateTime.Now;
            TimeSpan delayTimespan = notifyDelay ?? DefaultControlledNotifyDelay;
            if (_errorTimestamps.TryGetValue(message, out DateTime previousMessageTime))
            {
                if (now - previousMessageTime > delayTimespan)
                {
                    Notify(message);
                    _errorTimestamps[message] = now;
                }
            }
            else
            {
#if NETSTANDARD2_0
#else
                _errorTimestamps.TryAdd(message, now);
#endif
                Notify(message);
            }
        }

        public void NotifyRange(IEnumerable<GeneralMessage> messages)
        {
            foreach (GeneralMessage msg in messages)
            {
                Notify(msg);
            }
        }

        private void ProcessNotification()
        {
            if (_notifications.Count() == 1)
            {
                NotificationIndex = 0;
                UpdateNotification();
            }

            _messenger.Send(new UpdateViewMessage());
        }

        private void UpdateNotification()
        {
            if (NotificationCount > 0)
            {
                if (NotificationIndex >= NotificationCount)
                {
                    NotificationIndex = NotificationCount - 1;
                }

                CurrentNotification = _notificationHandler.ShowNotification(NotificationIndex);
            }
            else
            {
                NotificationIndex = -1;
                CurrentNotification = DefaultNotification;
            }
        }

        public Task DismissCurrentMessage()
        {
            int oldIndex = NotificationIndex;
            _notificationHandler.DismissNotification(NotificationIndex);
            if (!_notifications.Any())
            {
                NotificationIndex = 0;
            }
            else if (oldIndex >= NotificationCount)
            {
                NotificationIndex = _notifications.Count() - 1;
            }
            else
            {
                NotificationIndex = oldIndex--;
            }
            UpdateNotification();
            _messenger.Send(new UpdateViewMessage());
            return Task.CompletedTask;
        }

        public Task ClearAsync()
        {
            _notificationHandler.Clear();
            UpdateNotification();
            return Task.CompletedTask;
        }

        public string GetCurrentMessage(int index)
        {
            return _notificationHandler.Notifications[index].Message;
        }

        public Task ShowNextMessage()
        {
            if (NotificationIndex < NotificationCount - 1)
            {
                NotificationIndex++;
            }
            UpdateNotification();
            _messenger.Send(new UpdateErrorMessage());
            return Task.CompletedTask;
        }

        public Task ShowMessage(int index)
        {
            if (index < NotificationCount)
            {
                NotificationIndex = index;
            }
            UpdateNotification();
            _messenger.Send(new UpdateErrorMessage());
            return Task.CompletedTask;
        }

        public Task ShowPreviousMessage()
        {
            if (NotificationIndex != 0)
            {
                NotificationIndex--;
            }
            UpdateNotification();
            _messenger.Send(new UpdateErrorMessage());
            return Task.CompletedTask;
        }

        public Task IgnoreAllMessagesWithCurrentMessage()
        {
            int currentIndex = NotificationIndex;
            string msg = GetCurrentMessage(currentIndex);

            _notificationHandler.IgnoreMessage(msg);
            UpdateNotification();
            return Task.CompletedTask;
        }

        public void IgnoreAllMessagesWithSpecificTopic(string topic)
        {
            _notificationHandler.IgnoreTopic(topic);
        }

        public async Task DismissMessageAsync(int index)
        {
            NotificationIndex = index;

            await DismissCurrentMessage().ConfigureAwait(false);
        }

        public void SetApplicationStatus(string statusMessage)
        {
            SendMessage(new ApplicationStatusMessage(statusMessage));
        }

        public string ShowNotification(int index)
        {
            return _notificationHandler.ShowNotification(index);
        }

        public void AddNotification(string message)
        {
            _notificationHandler.AddNotification(message);
        }

        public void AddNotification(GeneralMessage logMessage)
        {
            _notificationHandler?.AddNotification(logMessage);
        }

        public void DismissNotification(int index)
        {
            _notificationHandler?.DismissNotification(index);
        }

        public void IgnoreMessage(string message)
        {
            _notificationHandler?.IgnoreMessage(message);
        }

        public void IgnoreTopic(string topic)
        {
            _notificationHandler?.IgnoreTopic(topic);
        }

        public void Clear()
        {
            _notificationHandler.Clear();
        }
        #endregion

    }
}

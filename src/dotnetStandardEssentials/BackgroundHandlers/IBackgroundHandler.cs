using NLog;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DotNetStandardEssentials
{
    public interface IBackgroundHandler : INotificationHandler
    {
        #region Modules
        ILogger Logger { get; }
        #endregion

        #region Messenger
        void RegisterMessage<T>(object recipient, Action<T> action);
        void SendMessage<T>(T message);
        void SendMessage<T>(T message, object context);
        void UnregisterMessages(object recipient);
        void SetApplicationStatus(string statusMessage);

        #endregion

        #region Logger
        void Trace(string message);
        void Debug(string message);
        void Info(string message);
        void Warn(string message);
        void Error(string message);
        void Error(Exception exception, string? message);

        #endregion

        #region ErrorHandler
        bool IsStartupFinished { get; set; }
        bool BuildMessagesLogOnly { get; set; }
        string CurrentNotification { get; }
        int NotificationIndex { get; }
        int NotificationCount { get; }
        bool HasNotifications { get; }



        //void NotifyRange(IEnumerable<GeneralMessage> messages);
        Task DismissMessageAsync(int index);
        //Task ShowMessage(int index);
        //Task ShowNextMessage();
        //Task ShowPreviousMessage();
        //Task IgnoreAllMessagesWithCurrentMessage();
        //void IgnoreAllMessagesWithSpecificTopic(string topic);
        //Task ClearAsync();
        #endregion

    }
}

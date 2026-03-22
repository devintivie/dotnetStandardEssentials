using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetStandardEssentials.Notifications
{
    public interface IMultipleNotificationsHandler : INotificationHandler
    {
        string ShowNotification(int index);
        List<GeneralMessage> Notifications { get; }
        void AddNotification(string message);
        void AddNotification(GeneralMessage logMessage);
        void DismissNotification(int index);
        void IgnoreMessage(string message);
        void IgnoreTopic(string topic);
        void Clear();
    }
}

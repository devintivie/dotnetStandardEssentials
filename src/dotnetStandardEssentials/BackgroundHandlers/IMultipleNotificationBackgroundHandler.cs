using DotNetStandardEssentials.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetStandardEssentials.BackgroundHandlers
{
    public interface IMultipleNotificationBackgroundHandler : IBackgroundHandler, IMultipleNotificationsHandler
    {
    }
}

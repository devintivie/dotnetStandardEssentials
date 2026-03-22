using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetStandardEssentials.BackgroundHandlers
{
    /// <summary>
    /// Interface which allows only one notification at a time as popup or
    /// as field in UI for display.
    /// </summary>
    public interface ISingleNotificationBackgroundHandler : IBackgroundHandler
    {
        void ControlledNotify(string message, GeneralMessageType messageType, TimeSpan? notifyDelay = null);
        Task DismissCurrentMessage();
    }
}

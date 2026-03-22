using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetStandardEssentials
{
    public interface INotificationHandler
    {
        void Notify(string message);
        void Notify(Exception exception);
        void Notify(GeneralMessage message);
    }
}

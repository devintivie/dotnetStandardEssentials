using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetStandardEssentials
{
    public class GeneralMessage
    {
        #region Properties
        public string Message { get; set; }

        public GeneralMessageType MessageType { get; set; }

        #endregion

        #region Constructors
        public GeneralMessage(string command, GeneralMessageType messageType)
        {
            Message = command;
            MessageType = messageType;
        }

        #endregion

        #region Methods

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(this, obj)) 
            { 
                return true; 
            }

            if (obj is null)
            {
                return false;
            }

            return Equals((GeneralMessage)obj);
        }

        public bool Equals(GeneralMessage other)
        {
            return Message == other.Message
                && MessageType == other.MessageType;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Message, MessageType);
        }

        #endregion

    }
}

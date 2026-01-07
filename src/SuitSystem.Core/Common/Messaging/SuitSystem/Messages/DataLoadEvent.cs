using System;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{
    [Serializable]
    public class DataLoadEvent
    {
        public DateTime DataLoadDate { get; set; }
        public DateTime FileDate { get; set; }
        public string DataloadKey { get; set; }
        [CanBeNull]
        public string FileName { get; set; }
        public string DisplayName
        {
            get
            {
                if (!(FileName is null))
                {
                    return $"{FileDate:MM/dd/yyyy}" + " : " + FileName;
                }

                return $"{FileDate:MM/dd/yyyy}";
            }
        }
    }
}
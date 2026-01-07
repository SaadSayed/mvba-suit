using System;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{

    [Serializable]
    public class MassMailPropertyAccount
    {
        public string AccountNumber { get; set; }
        public string GeoNumber { get; set; }
        public string AssessedName { get; set; }
    }
}
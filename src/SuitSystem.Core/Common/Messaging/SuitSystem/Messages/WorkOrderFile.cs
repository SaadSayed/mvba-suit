using System;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{
    [Serializable]
    public class WorkOrderFile
    {
        public string FileId { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public string FileName { get; set; }
        public DateTime CreateDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsPublic { get; set; }
    }
}
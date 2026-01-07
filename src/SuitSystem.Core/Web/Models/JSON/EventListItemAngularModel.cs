using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class EventListItemAngularModel
    {
        public int Id { get; set; }
        public string EventDescription { get; set; }
        public string EventUrl { get; set; }
        public string User { get; set; }
        public DateTime? CreateDate { get; set; }
        public string FormattedCreateDate { get; set; }
        public DateTime? EventDate { get; set; }
        public string FormattedEventDate { get; set; }
        public bool RollUp { get; set; }
        public string RollUpKey { get; set; }
        public string ParentKey { get; set; }
        public bool IsComment { get; set; }
        public bool Show { get; set; }
        public string Comment { get; set; }
        public string EventCategory { get; set; }
        public bool CanEdit { get; set; }
        public int CaseId { get; set; }
        public string ControlNumber { get; set; }
        public string CaseNumber { get; set; }
        public bool CanModify { get; set; }
        public string EventType { get; set; }
    }
}
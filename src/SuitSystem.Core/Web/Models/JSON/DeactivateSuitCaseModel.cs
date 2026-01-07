using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class DeactivateSuitCaseModel
    {
        public int CaseId { get; set; }
        public DateTime? EventDate { get; set; }
        public bool SendLastAction { get; set; }
    }
}
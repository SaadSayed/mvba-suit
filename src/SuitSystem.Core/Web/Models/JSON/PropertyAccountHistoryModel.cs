using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountHistoryModel
    {
        public bool CanDelete { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreatedBy { get; set; }
        public string DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public string Description { get; set; }
        public DateTime? EventDate { get; set; }
        public string TypeCode { get; set; }
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
        public bool ApplyCommentToAllAccountsForThisOwner { get; set; }
        public int Hash { get; set; }
    }
}
using System.Collections.Generic;

using JetBrains.Annotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadPreVerifyTaxRecordModel
    {
        public string AccountNumber { get; set; }
        public decimal BaseTax { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public decimal ExistingBaseTax { get; set; }
        [CanBeNull]
        public string ExistingLegal { get; set; }
        [CanBeNull]
        public string ExistingOwner { get; set; }
        [NotNull]
        public List<string> FileLineIds { get; } = new List<string>();
        [CanBeNull]
        public string Legal { get; set; }
        [CanBeNull]
        public string Owner { get; set; }
        public string SubjurisdictionCode { get; set; }
        public string TaxYear { get; set; }
    }
}
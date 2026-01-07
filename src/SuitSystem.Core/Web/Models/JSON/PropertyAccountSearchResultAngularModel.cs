using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountSearchResultAngularModel : IHaveDataLoadDetails, IHaveAccountNumberOwnerNameTotalDue
    {
        public string Key => EnterprisePropertyAccountId;
        public string EnterprisePropertyAccountId { get; set; }
        public string GeoNumber { get; set; }
        public string OwnerKey { get; set; }
        public string LegalDescription { get; set; }
        public bool HasLegalDescriptionOrUserComment { get; set; }
        public string Address { get; set; }
        public string Jurisdiction { get; set; }
        public string Subjurisdiction { get; set; }
        public decimal BaseTax { get; set; }
        public string Holds { get; set; }
        public List<KeyValue> ExistingCases { get; set; }
        public string CauseNumber { get; set; }
        public string BankruptcyCaseNumber { get; set; }
        public string LastWorksheet { get; set; }
        public string LastUserComment { get; set; }
        public string ReturnDate { get; set; }
        public string YearsDue { get; set; }
        public string JudgmentDate { get; set; }
        public string DateFiled { get; set; }
        public string LastAction { get; set; }
        public string AccountNumber { get; set; }
        public string OwnerName { get; set; }
        public decimal TotalDue { get; set; }
        [CanBeNull]
        public string DataLoadDate { get; set; }
        [CanBeNull]
        public string DataLoadFileName { get; set; }
    }
}
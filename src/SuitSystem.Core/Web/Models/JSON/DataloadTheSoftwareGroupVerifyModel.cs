using System.Collections.Generic;

using SuitSystem.Core.Web.Service.Mediator;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadTheSoftwareGroupVerifyModel : IHaveAlert, IDataloadVerifyModel, IHaveMissingSubjurisdictionCodes, IHaveMissingPropertyTypeCodes, IHaveOtherUnhandledCodes
    {
        public string FileName { get; set; }
        public string DataloadFileDate { get; set; }
        public IList<TheSoftwareGroupTotal> Totals { get; set; }
        public bool ArchiveFiles { get; set; }
        public string MaxTaxYearWanted { get; set; }
        public IList<DataloadPreVerifyResultItemModel> Messages { get; set; }
        public DropDownListModel SplitAccountsFile { get; set; }
        public bool AdjustedTaxAmounts { get; set; }
        public string PercentBaseTaxGreaterThanOriginalTax { get; set; }

        public DropDownListModel Jurisdiction { get; set; }
        public string JurisdictionKey { get; set; }
        public string ClientSoftwareType { get; set; }
        public DropDownListModel MappingCode { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public IList<CodeWithMappingOptionsModel> MissingPropertyTypeCodes { get; set; } = new List<CodeWithMappingOptionsModel>();
        public IList<CodeWithMappingOptionsModel> MissingSubjurisdictionCodes { get; set; } = new List<CodeWithMappingOptionsModel>();
        public IList<CodeWithMappingOptionsModel> OtherUnhandledCodes { get; set; } = new List<CodeWithMappingOptionsModel>();
    }
}
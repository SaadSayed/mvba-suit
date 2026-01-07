using System.Collections.Generic;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadTrueAutomationVerifyModel : IHaveAlert, IDataloadVerifyModel, IHaveMissingSubjurisdictionCodes, IHaveMissingPropertyTypeCodes, IHaveOtherUnhandledCodes
    {
        public string FileName { get; set; }
        public string DataloadFileDate { get; set; }
        public bool ShowMappingCode { get; set; }
        public string JurisdictionCode { get; set; }
        public IList<DataloadVerifyTotal> Totals { get; set; }
        public bool ArchiveFiles { get; set; }
        public string MaxTaxYearWanted { get; set; }
        public IList<DataloadPreVerifyResultItemModel> Messages { get; set; }
        public DropDownListModel SecondaryFile { get; set; }

        public DropDownListModel Jurisdiction { get; set; } = new DropDownListModel();
        public string JurisdictionKey { get; set; }
        public DropDownListModel MappingCode { get; set; } = new DropDownListModel();
        public string ClientSoftwareType { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public IList<CodeWithMappingOptionsModel> MissingPropertyTypeCodes { get; set; } = new List<CodeWithMappingOptionsModel>();
        public IList<CodeWithMappingOptionsModel> MissingSubjurisdictionCodes { get; set; } = new List<CodeWithMappingOptionsModel>();
        public IList<CodeWithMappingOptionsModel> OtherUnhandledCodes { get; set; } = new List<CodeWithMappingOptionsModel>();
    }
}
using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountTaxDataAngularModel : IHaveAlert
    {
        public List<PropertyAccountTaxRecordModel> Items { get; set; } = new List<PropertyAccountTaxRecordModel>();
        public List<PropertyAccountTaxRecordModel> NewItems { get; set; } = new List<PropertyAccountTaxRecordModel>();
        public SemanticDropDownListModel RollbackIndicator { get; set; }
        public SemanticDropDownListModel SplitPayType { get; set; }
        public SemanticDropDownListModel UncollectibleType { get; set; }
        public DropDownListModel Subjurisdiction { get; set; }
        public DateTime? DataLoadDate { get; set; }
        public string DataLoadFileName { get; set; }
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
        public bool HasMiscellaneousData { get; set; }
        public string DataLoadKey { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
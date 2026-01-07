using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class YearTotalsModel : IHaveValidation, IHaveAlert
    {
        public string ReportDownloadType { get; set; } = ReportOutputType.Docx.Key;
        public List<KeyValue> Jurisdictions { get; set; } = new List<KeyValue>();
        public KeyValue Jurisdiction { get; set; } = new KeyValue();
        public MultiSelectModel Subjurisdictions { get; set; } = new MultiSelectModel();
        public List<SelectableListItem> SelectedSubjurisdictions { get; set; } = new List<SelectableListItem>();
        public string Insolvent { get; set; } = IncludeExcludeOnly.Exclude.Key;
        public List<KeyValue> PropertyAccountTypes { get; set; }
        public string SelectedReportType { get; set; }
        public DropDownListModel Dataloads { get; set; } = new DropDownListModel();
        public KeyValue Dataload { get; set; } = new KeyValue();
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel
        {
            Properties = new List<PropertyValidationModel>
            {
                new PropertyValidationModel("JurisdictionId", new RulesModel { IsRequired = true })
            }
        };
        public string ClassName { get; set; }
    }
}
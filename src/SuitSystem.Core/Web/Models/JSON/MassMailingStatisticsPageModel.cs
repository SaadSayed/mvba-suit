using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MassMailingStatisticsPageModel : IHaveValidation, IHaveAlert
    {
        public string ReportType { get; set; }
        public DropDownListModel Counties { get; set; }
        public MultiSelectModel Subjurisdictions { get; set; }
        public DropDownListModel LetterTemplates { get; set; }
        public DropDownListModel Requesters { get; set; }
        public MultiSelectModel Jurisdictions { get; set; }
        public DropDownListModel Operators { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel
        {
            Properties = new List<PropertyValidationModel>
            {
                new PropertyValidationModel(
                    nameof(Counties),
                    new RulesModel
                    {
                        IsRequired = true
                    })
            }
        };
        public string ClassName { get; set; }
    }
}
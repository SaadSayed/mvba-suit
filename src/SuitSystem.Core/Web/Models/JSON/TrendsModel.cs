using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TrendsModel : IHaveValidation, IHaveAlert
    {
        public List<KeyValue> Jurisdictions { get; set; } = new List<KeyValue>();
        public KeyValue Jurisdiction { get; set; } = new KeyValue();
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
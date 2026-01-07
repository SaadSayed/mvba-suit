using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class ValidationModel
    {
        public ValidationModel(IList<PropertyValidationModel> properties)
        {
            Properties = properties;
        }

        public ValidationModel()
        {
            Properties = new List<PropertyValidationModel>();
        }

        public bool HasErrors { get; set; }
        public IList<PropertyValidationModel> Properties { get; set; }
    }
}
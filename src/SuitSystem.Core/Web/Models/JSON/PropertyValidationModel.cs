namespace SuitSystem.Core.Web.Models.JSON
{

    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class PropertyValidationModel
    {
        public PropertyValidationModel()
        {
        }

        public PropertyValidationModel(string property, RulesModel rules)
        {
            Property = property;
            Rules = rules;
        }

        public PropertyValidationModel(string className, string property, RulesModel rules)
        {
            Property = property;
            Rules = rules;
            ClassName = className;
        }

        public string Property { get; set; }
        public string ClassName { get; set; }
        public RulesModel Rules { get; set; }
    }
}
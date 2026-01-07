namespace SuitSystem.Core.Web.Models.JSON
{

    public class EntitySortModel
    {
        public SemanticRadioButtonListModel SortOrder { get; set; } = new SemanticRadioButtonListModel();
        public SemanticRadioButtonListModel OrderDirection { get; set; } = new SemanticRadioButtonListModel();
    }
}
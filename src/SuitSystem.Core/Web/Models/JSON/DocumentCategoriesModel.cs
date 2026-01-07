using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentCategoriesModel : IHaveAlert
    {
        public SemanticDropDownListModel DocumentCategory { get; set; } = new SemanticDropDownListModel();
        public List<DocumentCategoryModel> DocumentCategories { get; set; } = new List<DocumentCategoryModel>();
        public string EntityType { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
    }
}
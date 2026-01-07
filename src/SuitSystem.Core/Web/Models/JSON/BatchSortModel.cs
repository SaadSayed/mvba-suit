namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BatchSortModel
    {
        public string SearchTerm { get; set; }
        public string SortBy { get; set; } = nameof(BatchListItemModel.DateCreated);
        public bool OrderByDescending { get; set; } = true;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SortModel
    {
        public SortModel()
        {
            OrderByDescending = true;
            SortBy = FilesSortByOptions.LastUpdatedAt.Key;
        }

        public SortModel(string defaultSortBy, bool orderByDescending)
        {
            OrderByDescending = orderByDescending;
            SortBy = defaultSortBy;
        }

        public int Id { get; set; }
        public string SortBy { get; set; }
        public bool OrderByDescending { get; set; }
    }
}
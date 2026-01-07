using MvbaCore;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class BatchesSortBy : NamedConstant<BatchesSortBy>
    {
        public static readonly BatchesSortBy Name = new BatchesSortBy(nameof(BatchListItemModel.Name), "Name", 1);
        public static readonly BatchesSortBy CreatedBy = new BatchesSortBy(nameof(BatchListItemModel.CreatedBy), "Created By", 2);
        public static readonly BatchesSortBy Owner = new BatchesSortBy(nameof(BatchListItemModel.Owner), "Owner", 3);
        [DefaultKey]
        public static readonly BatchesSortBy DateCreated = new BatchesSortBy(nameof(BatchListItemModel.DateCreated), "Date Created", 3);

        private BatchesSortBy(string key, string description, int displayOrderNumber)
        {
            Description = description;
            DisplayOrderNumber = displayOrderNumber;
            Add(key, this);
        }

        public string Description { get; }
        public int DisplayOrderNumber { get; }
    }
}
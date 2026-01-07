using MvbaCore;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class BankruptcySearchSortBy : NamedConstant<BankruptcySearchSortBy>
    {
        [DefaultKey]
        public static readonly BankruptcySearchSortBy DateFiled = new BankruptcySearchSortBy("datefiled", "Date Filed", 1);
        public static readonly BankruptcySearchSortBy TotalClaimed = new BankruptcySearchSortBy("totalclaimed", "Total Claimed", 2);
        public static readonly BankruptcySearchSortBy TotalDue = new BankruptcySearchSortBy("totaldue", "Total Due", 3);

        private BankruptcySearchSortBy(string key, string description, int displayOrderNumber)
        {
            Description = description;
            DisplayOrderNumber = displayOrderNumber;
            Add(key, this);
        }

        public string Description { get; }
        public int DisplayOrderNumber { get; }
    }
}
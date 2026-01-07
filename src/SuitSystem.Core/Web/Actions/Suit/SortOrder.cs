using System.Collections.Generic;

using MvbaCore;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Suit
{
    public class SortOrder : NamedConstant<SortOrder>
    {
        public static readonly SortOrder AccountNumber = new SortOrder("accountnumber", "Account Number", new List<string> { nameof(Tract) }, 1);
        public static readonly SortOrder AssessedName = new SortOrder("assessedname", "Assessed Name", new List<string> { nameof(Tract) }, 2);
        public static readonly SortOrder TotalDue = new SortOrder("totaldue", "Total Due", new List<string> { nameof(Tract) }, 3);
        public static readonly SortOrder CauseNumber = new SortOrder("causenumber", "Cause Number", new List<string> { nameof(Case), nameof(SettingCase) }, 1);
        public static readonly SortOrder DateFiled = new SortOrder("datefiled", "Date Filed", new List<string> { nameof(Case), nameof(SettingCase) }, 2);
        public static readonly SortOrder JudgmentDate = new SortOrder("judgmentdate", "Judgment Date", new List<string> { nameof(Case) }, 3);
        public static readonly SortOrder DefendantStyling = new SortOrder("defendantstyling", "Defendant Styling", new List<string> { nameof(Case) }, 4);

        [DefaultKey]
        public static readonly SortOrder Custom = new SortOrder("custom", "Custom", new List<string> { nameof(Case), nameof(Tract), nameof(SettingCase) }, 9);

        private SortOrder(string key, string description, List<string> entities, int displayOrderNumber)
        {
            Description = description;
            Entities = entities;
            DisplayOrderNumber = displayOrderNumber;

            Add(key, this);
        }

        public string Description { get; }
        public List<string> Entities { get; }
        public int DisplayOrderNumber { get; }
    }
}
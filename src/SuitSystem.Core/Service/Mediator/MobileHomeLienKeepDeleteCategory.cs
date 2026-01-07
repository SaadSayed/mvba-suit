using System.Linq;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Core.Service.Mediator
{
    public class MobileHomeLienKeepDeleteCategory : NamedConstant<MobileHomeLienKeepDeleteCategory>
    {
        public static readonly MobileHomeLienKeepDeleteCategory NotInImpact = new MobileHomeLienKeepDeleteCategory("not-in-impact", "01. Delete - Not in iMPACT", 1, x => false);
        public static readonly MobileHomeLienKeepDeleteCategory TaxesPaid = new MobileHomeLienKeepDeleteCategory("taxes-paid", "02. Delete - Taxes Paid", 2, x => x.TaxesPaid);
        public static readonly MobileHomeLienKeepDeleteCategory UnderJudgment = new MobileHomeLienKeepDeleteCategory("under-judgment", "03. Keep - Under judgment", 3, x => !string.IsNullOrEmpty(x.ActiveSuitJudgmentDate));
        public static readonly MobileHomeLienKeepDeleteCategory UnderSuit = new MobileHomeLienKeepDeleteCategory("under-suit", "04. Keep - Under suit", 4, x => !string.IsNullOrEmpty(x.ActiveSuitCauseNumber));
        public static readonly MobileHomeLienKeepDeleteCategory UnderBankruptcy = new MobileHomeLienKeepDeleteCategory("under-bankruptcy", "05. Keep - Under Bankruptcy", 5, x => !string.IsNullOrEmpty(x.BankruptcyCaseNumber));
        public static readonly MobileHomeLienKeepDeleteCategory PayoutOrDeferral = new MobileHomeLienKeepDeleteCategory("payout-deferral", "06. Keep - Payout/Deferral", 6, x => x.Holds.Contains("Over 65 Deferral") || x.Holds.Contains("Payout Agreement") || x.Holds.Contains("Homestead Payout"));
        public static readonly MobileHomeLienKeepDeleteCategory UnderJudgmentAtClient = new MobileHomeLienKeepDeleteCategory("under-judgment-at-client", "07. Review - Under judgment according to client", 7, x => !string.IsNullOrEmpty(x.AccountTaxOfficeJudgmentDate));
        public static readonly MobileHomeLienKeepDeleteCategory UnderSuitAtClient = new MobileHomeLienKeepDeleteCategory("under-suit-at-client", "08. Review - Under suit according to client", 8, x => !string.IsNullOrEmpty(x.AccountTaxOfficeCauseNumber));
        public static readonly MobileHomeLienKeepDeleteCategory UnderJudgmentPerAccount = new MobileHomeLienKeepDeleteCategory("under-judgment-per-account", "09. Review - Under judgment according to tax roll account", 9, x => !string.IsNullOrEmpty(x.AccountMvbaJudgmentDate));
        public static readonly MobileHomeLienKeepDeleteCategory UnderSuitPerAccount = new MobileHomeLienKeepDeleteCategory("under-suit-per-account", "10. Review - Under suit according to tax roll account", 10, x => !string.IsNullOrEmpty(x.AccountMvbaCauseNumber));
        public static readonly MobileHomeLienKeepDeleteCategory MultipleAccountMatches = new MobileHomeLienKeepDeleteCategory("multiple-account-matches", "11. Multiple Account Matches - See Comments", 11, x => x.MultipleMatchesDetails.Any());
        public static readonly MobileHomeLienKeepDeleteCategory NoReasonToKeep = new MobileHomeLienKeepDeleteCategory("no-reason-to-keep", "12. Delete - No reason to keep", 12, x => true);

        private MobileHomeLienKeepDeleteCategory(string key, string csvFileDescription, int processOrder, Antlr.Runtime.Misc.Func<TdhcaResponseFileRecord, bool> isMatch)
        {
            CsvFileDescription = csvFileDescription;
            ProcessOrder = processOrder;
            IsMatch = isMatch;
            Add(key, this);
        }
        public string CsvFileDescription { get; }
        public int ProcessOrder { get; }
        public Antlr.Runtime.Misc.Func<TdhcaResponseFileRecord, bool> IsMatch { get; }
    }
}
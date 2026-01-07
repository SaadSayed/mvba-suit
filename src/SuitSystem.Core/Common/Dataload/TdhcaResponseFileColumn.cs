using System;
using System.Collections.Generic;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Common.Dataload
{
	public class TdhcaResponseFileColumn : NamedConstant<TdhcaResponseFileColumn>
	{
		public static readonly TdhcaResponseFileColumn LabelNumber = new TdhcaResponseFileColumn("label-number","Label Number", 0, x=>x.LabelNumber);
		public static readonly TdhcaResponseFileColumn SerialNumber = new TdhcaResponseFileColumn("serial-number","Serial Number", 1, x=>x.SerialNumber);
		public static readonly TdhcaResponseFileColumn TaxUnitNumber = new TdhcaResponseFileColumn("tax-unit-number","Tax Unit Nbr", 2, x=>x.TaxUnitNumber);
		public static readonly TdhcaResponseFileColumn TaxUnitName = new TdhcaResponseFileColumn("tax-unit-name","Tax Unit Name", 3, x=>x.TaxUnitName);
		public static readonly TdhcaResponseFileColumn RollAccountNumber = new TdhcaResponseFileColumn("roll-account-number","Roll Accnt Nbr", 4, x=>x.RollAccountNumber);
		public static readonly TdhcaResponseFileColumn TaxYear = new TdhcaResponseFileColumn("tax-year","Year", 5, x=>x.TaxYear.ToString());
		public static readonly TdhcaResponseFileColumn Reason = new TdhcaResponseFileColumn("reason","Reason", 6, x=>x.Reason);
		public static readonly TdhcaResponseFileColumn KeepDeleteCategory = new TdhcaResponseFileColumn("keep-delete-category","Keep Delete Category", 7, x=>x.KeepDeleteCategory.CsvFileDescription);
		public static readonly TdhcaResponseFileColumn DataLoadAccountNumber = new TdhcaResponseFileColumn("dataload-account-number","Dataload Account Number", 8, x=>x.DataloadAccountNumber);
		public static readonly TdhcaResponseFileColumn JurisdictionCodeAndName = new TdhcaResponseFileColumn("jurisdiction-code-and-name","Jurisdiction", 9, x=>x.JurisdictionCodeAndName);
		public static readonly TdhcaResponseFileColumn Holds = new TdhcaResponseFileColumn("holds","Holds", 10, x=>x.Holds);
		public static readonly TdhcaResponseFileColumn BankruptcyCaseNumber = new TdhcaResponseFileColumn("bankruptcy-case-number","Bankruptcy Case Number", 11, x=>x.BankruptcyCaseNumber);
		public static readonly TdhcaResponseFileColumn CauseNumber = new TdhcaResponseFileColumn("cause number","Cause Number", 12, x=>x.ActiveSuitCauseNumber);
		public static readonly TdhcaResponseFileColumn JudgmentDate = new TdhcaResponseFileColumn("judgment-date","Judgment Date", 13, x=>x.ActiveSuitJudgmentDate);
		public static readonly TdhcaResponseFileColumn TaxOfficeCauseNumber = new TdhcaResponseFileColumn("tax-office-cause number", "Tax Office Cause Number", 14, x => x.AccountTaxOfficeCauseNumber);
		public static readonly TdhcaResponseFileColumn TaxOfficeJudgmentDate = new TdhcaResponseFileColumn("tax-office-judgment-date", "Tax Office Judgment Date", 15, x => x.AccountTaxOfficeJudgmentDate);
		public static readonly TdhcaResponseFileColumn AccountMvbaCauseNumber = new TdhcaResponseFileColumn("account-mvba-cause-number", "Account Mvba Cause Number", 16, x => x.AccountMvbaCauseNumber);
		public static readonly TdhcaResponseFileColumn AccountMvbaJudgmentDate = new TdhcaResponseFileColumn("account-mvba-judgment-date", "Account Mvba Judgment Date", 17, x => x.AccountMvbaJudgmentDate);
		public static readonly TdhcaResponseFileColumn HowAccountNumbersMatch = new TdhcaResponseFileColumn("how-account-numbers-match", "How Account Numbers Match", 18, x => x.HowAccountsNumbersMatch);
		public static readonly TdhcaResponseFileColumn Comments = new TdhcaResponseFileColumn("comments","Comments", 19, x=>string.Join("; ", x.Comments.Concat(x.MultipleMatchesDetails)));

		private TdhcaResponseFileColumn(string key, string csvColumnHeader, int columnIndex, Func<TdhcaResponseFileRecord, string> getValue)
		{
			Add(key, this);
			CsvColumnHeader = csvColumnHeader;
			ColumnIndex = columnIndex;
			GetValue = getValue;
		}

		public string CsvColumnHeader { get; }
		public int ColumnIndex { get; }
		public Func<TdhcaResponseFileRecord, string> GetValue { get; }
	}

    public class TdhcaResponseFileRecord : TdhcaFileRecord, IHaveSuitAuditFields
    {
        public MobileHomeLienKeepDeleteCategory KeepDeleteCategory { get; set; }
        public string HowAccountsNumbersMatch { get; set; }
        public string DataloadAccountNumber { get; set; }
        public string Holds { get; set; }
        public string BankruptcyCaseNumber { get; set; }
        public string ActiveSuitCauseNumber { get; set; }
        public string AccountTaxOfficeCauseNumber { get; set; }
        public string AccountMvbaCauseNumber { get; set; }
        public string ActiveSuitJudgmentDate { get; set; }
        public string AccountTaxOfficeJudgmentDate { get; set; }
        public string AccountMvbaJudgmentDate { get; set; }
        public bool TaxesPaid { get; set; }
        public IList<string> Comments { get; set; } = new List<string>();
        public string JurisdictionCodeAndName { get; set; }
        public List<string> MultipleMatchesDetails { get; set; } = new List<string>();
    }

}
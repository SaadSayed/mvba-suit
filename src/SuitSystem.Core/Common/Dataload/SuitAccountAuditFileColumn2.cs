using System;

using MvbaCore;

using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Common.Dataload
{
	public class SuitAccountAuditFileColumn2 : NamedConstant<SuitAccountAuditFileColumn2>
	{
		public static readonly SuitAccountAuditFileColumn2 JurisdictionCode = new SuitAccountAuditFileColumn2("jurisdiction-code","JurCode", 0, x=>x.JurisdictionCode);
		public static readonly SuitAccountAuditFileColumn2 JurisdictionName = new SuitAccountAuditFileColumn2("jurisdiction-name","Jurisdiction Name", 1, x=>x.JurisdictionName);
		public static readonly SuitAccountAuditFileColumn2 DataloadAccountNumber = new SuitAccountAuditFileColumn2("dataload-account-number","Dataload Account Number", 2, x=>x.DataloadAccountNumber);
		public static readonly SuitAccountAuditFileColumn2 ActiveSuitCauseNumber = new SuitAccountAuditFileColumn2("active-suit-cause-number","Active Suit Cause Number", 3, x=>x.ActiveSuitCauseNumber);
		public static readonly SuitAccountAuditFileColumn2 ActiveSuitJudgmentDate = new SuitAccountAuditFileColumn2("active-suit-judgment Date","Active Suit Judgment Date", 4, x=>x.ActiveSuitJudgmentDate);
		public static readonly SuitAccountAuditFileColumn2 TaxOfficeCauseNumber = new SuitAccountAuditFileColumn2("tax-office-cause-number","Tax Office Cause Number", 5, x=>x.AccountTaxOfficeCauseNumber);
		public static readonly SuitAccountAuditFileColumn2 TaxOfficeJudgmentDate = new SuitAccountAuditFileColumn2("tax-office-judgment-date","Tax Office Judgment Date", 6, x=>x.AccountTaxOfficeJudgmentDate);
		public static readonly SuitAccountAuditFileColumn2 AccountMvbaCauseNumber = new SuitAccountAuditFileColumn2("account-mvba-cause-number", "Account Mvba Cause Number", 16, x => x.AccountMvbaCauseNumber);
		public static readonly SuitAccountAuditFileColumn2 AccountMvbaJudgmentDate = new SuitAccountAuditFileColumn2("account-mvba-judgment-date", "Account Mvba Judgment Date", 17, x => x.AccountMvbaJudgmentDate);
		public static readonly SuitAccountAuditFileColumn2 Comments = new SuitAccountAuditFileColumn2("comments","Comments", 19, x=>string.Join("; ", x.Comments));

		private SuitAccountAuditFileColumn2(string key, string csvColumnHeader, int columnIndex, Func<SuitAccountAuditInfo, string> getValue)
		{
			Add(key, this);
			CsvColumnHeader = csvColumnHeader;
			ColumnIndex = columnIndex;
			GetValue = getValue;
		}

		public string CsvColumnHeader { get; }
		public int ColumnIndex { get; }
		public Func<SuitAccountAuditInfo, string> GetValue { get; }
	}
}
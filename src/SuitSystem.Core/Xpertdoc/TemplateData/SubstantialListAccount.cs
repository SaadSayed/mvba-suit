using System;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class SubstantialListAccount : IHaveDataLoadDetails
	{
		public string EnterprisePropertyAccountId { get; set; }
		public string AccountNumber { get; set; }
		public string OwnerName { get; set; }
		public string OwnerAddress { get; set; }
		public bool HasBankruptcyNumber => !BankruptcyNumber.IsNullOrEmpty(true);
		public string BankruptcyNumber { get; set; }
		public decimal BaseTax { get; set; }
		public bool HasCauseNumber => !CauseNumber.IsNullOrEmpty(true);
		public string CauseNumber { get; set; }
		public string Comments { get; set; }
		public string DateFiled { get; set; }
		public string DataLoadDate { get; set; }
		public string DataLoadFileName { get; set; }
		public string GeoNumber { get; set; }
		public bool HasComments => !Comments.IsNullOrEmpty(true);
		public bool HasGeoNumber => !GeoNumber.IsNullOrEmpty(true);
		public string Holds { get; set; }
		public bool IsReturn => !ReturnDate.IsNullOrEmpty(true);
		public bool HasJudgmentDate => !JudgmentDate.IsNullOrEmpty(true);
		public string JudgmentDate { get; set; }
		public string LastWorkSheet { get; set; }
		public string LegalDescription { get; set; }
		public string ReturnDate { get; set; }
		public decimal TotalDue { get; set; }
		public string YearsDue { get; set; }
		public bool HasLegalDescription => !LegalDescription.IsNullOrEmpty(true);
		public bool HasLastWorkSheet => !LastWorkSheet.IsNullOrEmpty(true);
		public bool HasDateFiled => !DateFiled.IsNullOrEmpty(true);
		public bool HasLastAction => !LastAction.IsNullOrEmpty(true);
		public string LastAction { get; set; }
	}
}
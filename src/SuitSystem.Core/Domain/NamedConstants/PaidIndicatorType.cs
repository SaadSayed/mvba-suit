using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class PaidIndicatorType : NamedConstant<PaidIndicatorType>
	{
		public static readonly PaidIndicatorType Half = new PaidIndicatorType("Half", "Half Pay", "H");
		/// <summary>
		/// don't use this to check for unpaid b/c Half and Quarter are also unpaid types.  Use != PaidIndicatorType.Yes
		/// </summary>
		[DefaultKey]
		public static readonly PaidIndicatorType No = new PaidIndicatorType("No", "No", "N");
		public static readonly PaidIndicatorType Quarter = new PaidIndicatorType("Quarter", "Quarter Pay", "Q");
		public static readonly PaidIndicatorType Yes = new PaidIndicatorType("Yes", "Yes", "Y");

		private PaidIndicatorType(string key, string description, string dataloadFileCode)
		{
			Description = description;
		    DataloadFileCode = dataloadFileCode;
			Add(dataloadFileCode, this);
		    Add(key, this);
		}

		public string Description { get; }
	    public string DataloadFileCode { get; }

		public static PaidIndicatorType Match(string value)
		{
			return GetAll().FirstOrDefault(x => x.Key == value || x.Description == value);
		}
	}

	public class BankruptcyClaimType : NamedConstant<BankruptcyClaimType>
	{
		[DefaultKey]
		public static readonly BankruptcyClaimType AdminExpenseClaim = new BankruptcyClaimType("adminexpenseclaim", "Admin Expense Claim", DocumentType.AdminExpenseClaim);
		public static readonly BankruptcyClaimType ProofOfClaim = new BankruptcyClaimType("proofofclaim", "Proof of Claim", DocumentType.ProofOfClaim);

		private BankruptcyClaimType(string key, string description, DocumentType documentType)
		{
			Description = description;
			DocumentType = documentType;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
		public DocumentType DocumentType { get; }
	}
}
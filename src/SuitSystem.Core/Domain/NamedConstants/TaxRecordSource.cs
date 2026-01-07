using System;
using System.Collections.Generic;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class TaxRecordSource : NamedConstant<TaxRecordSource>
	{
		public static readonly TaxRecordSource BankruptcyAdminExpenseClaimTaxRecordsSourceWithFallBackToBankruptcyTaxRecordsSource = new TaxRecordSource(
			"BankruptcyAdminExpenseClaimTaxRecordsWithFallBackToBankruptcyTaxRecords",
			null,
			null,
			(selectedData, propertyAccount) =>
				{
					if (propertyAccount.BankruptcyClaimTaxRecords.Where(x => x.ClaimType == BankruptcyClaimType.AdminExpenseClaim).IsNullOrEmpty())
					{
						var bankruptcyCase = propertyAccount.BankruptcyTract.BankruptcyCase;
						return bankruptcyCase.DateFiled.HasValue ? propertyAccount.BankruptcyTaxRecords.Where(x => x.TaxYear > bankruptcyCase.DateFiled.Value.Year) : new List<BankruptcyTaxRecord>();
					}
					return propertyAccount.BankruptcyClaimTaxRecords.Where(x => x.ClaimType == BankruptcyClaimType.AdminExpenseClaim);
				},
			propertyAccount => propertyAccount.BankruptcyClaimTaxRecords.Where(x => x.ClaimType == BankruptcyClaimType.AdminExpenseClaim).IsNullOrEmpty()
				                   ? TaxRecordType.BankruptcyTaxRecord
				                   : TaxRecordType.BankruptcyAdminExpenseClaimTaxRecord);

		public static readonly TaxRecordSource BankruptcyClaimTaxRecordsSourceWithFallBackToBankruptcyTaxRecordsSource = new TaxRecordSource(
			"BankruptcyClaimTaxRecordsWithFallBackToBankruptcyTaxRecords",
			null,
			null,
			(selectedData, propertyAccount) => propertyAccount.BankruptcyClaimTaxRecords,
			propertyAccount => propertyAccount.BankruptcyClaimTaxRecords.Where(x => x.ClaimType == BankruptcyClaimType.ProofOfClaim).IsNullOrEmpty()
				                   ? TaxRecordType.BankruptcyTaxRecord
				                   : TaxRecordType.BankruptcyProofOfClaimTaxRecord);
		public static readonly TaxRecordSource BankruptcyProofOfClaimTaxRecordsSourceWithFallBackToBankruptcyTaxRecordsSource = new TaxRecordSource(
			"BankruptcyProofOfClaimTaxRecordsWithFallBackToBankruptcyTaxRecords",
			null,
			null,
			(selectedData, propertyAccount) =>
				{
					if (!propertyAccount.BankruptcyClaimTaxRecords.Where(x => x.ClaimType == BankruptcyClaimType.ProofOfClaim).IsNullOrEmpty())
					{
						return propertyAccount.BankruptcyClaimTaxRecords
							.Where(x => x.ClaimType == BankruptcyClaimType.ProofOfClaim);
					}
					var bankruptcyCase = propertyAccount.BankruptcyTract.BankruptcyCase;
					return bankruptcyCase.DateFiled.HasValue
						       ? propertyAccount.BankruptcyTaxRecords.Where(x => x.TaxYear <= bankruptcyCase.DateFiled.Value.Year)
						       : new List<BankruptcyTaxRecord>();
				},
			propertyAccount => propertyAccount.BankruptcyClaimTaxRecords.Where(x => x.ClaimType == BankruptcyClaimType.ProofOfClaim).IsNullOrEmpty()
				                   ? TaxRecordType.BankruptcyTaxRecord
				                   : TaxRecordType.BankruptcyProofOfClaimTaxRecord);

		public static readonly TaxRecordSource BankruptcyTaxRecordsSourceOnly = new TaxRecordSource(
			"BankruptcyTaxRecordsOnly",
			null,
			null,
			(selectedData, propertyAccount) => propertyAccount.BankruptcyTaxRecords,
			propertyAccount => TaxRecordType.BankruptcyTaxRecord);

		public static readonly TaxRecordSource JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource = new TaxRecordSource(
			"JudgementTaxRecordsWithFallBackToTractTaxRecords",
			propertyAccount => propertyAccount.JudgmentTaxRecords.Count != 0
								   ? (IEnumerable<IConvertibleToTaxRecordDto>)propertyAccount.JudgmentTaxRecords
				                   : propertyAccount.TractTaxRecords,
			propertyAccount => propertyAccount.JudgmentTaxRecords.Count != 0
                                   ? TaxRecordType.JudgmentTaxRecord
				                   : TaxRecordType.TractTaxRecord, null, null);
		public static readonly TaxRecordSource SelectedTractsTaxRecordsWithFallBackToBankruptcyTaxRecords = new TaxRecordSource(
			"SelectedTractsTaxRecordsWithFallBackToBankruptcyTaxRecords",
			null,
			null,
			(selectedData, propertyAccount) => !selectedData.ClaimantTracts.Any() ? propertyAccount.BankruptcyTaxRecords : selectedData.ClaimantTracts.Contains(propertyAccount.BankruptcyTract) ? propertyAccount.BankruptcyTaxRecords : new List<BankruptcyTaxRecord>(),
			propertyAccount => TaxRecordType.BankruptcyTaxRecord);

		public static readonly TaxRecordSource TractTaxRecordsSourceOnly = new TaxRecordSource(
			"TractTaxRecordsOnly",
			propertyAccount => propertyAccount.TractTaxRecords,
			propertyAccount => TaxRecordType.TractTaxRecord, null, null);

		private TaxRecordSource(string key,
								Func<TractPropertyAccount, IEnumerable<IConvertibleToTaxRecordDto>> getTaxRecords,
		                        Func<TractPropertyAccount, TaxRecordType> getTaxRecordType,
		                        Func<SelectedData, BankruptcyPropertyAccount, IEnumerable<IBankruptcyTaxRecord>> getBankruptcyTaxRecords,
		                        Func<BankruptcyPropertyAccount, TaxRecordType> getBankruptcyTaxRecordType)
		{
			Add(key, this);
			GetTaxRecords = getTaxRecords;
			GetTaxRecordType = getTaxRecordType;
			GetBankruptcyTaxRecords = getBankruptcyTaxRecords;
			GetBankruptcyTaxRecordType = getBankruptcyTaxRecordType;
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public Func<BankruptcyPropertyAccount, TaxRecordType> GetBankruptcyTaxRecordType { get; }
		public Func<SelectedData, BankruptcyPropertyAccount, IEnumerable<IBankruptcyTaxRecord>> GetBankruptcyTaxRecords { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public Func<TractPropertyAccount, TaxRecordType> GetTaxRecordType { get; }
		public Func<TractPropertyAccount, IEnumerable<IConvertibleToTaxRecordDto>> GetTaxRecords { get; }
	}

	public class TaxRecordType : NamedConstant<TaxRecordType>
	{
		public static readonly TaxRecordType BankruptcyAdminExpenseClaimTaxRecord = new TaxRecordType("bankruptcyadminexpenseclaimtaxrecord");
		public static readonly TaxRecordType BankruptcyProofOfClaimTaxRecord = new TaxRecordType("bankruptcyproofofclaimtaxrecord");
		public static readonly TaxRecordType BankruptcyTaxRecord = new TaxRecordType("bankruptcytaxrecord");
		public static readonly TaxRecordType JudgmentTaxRecord = new TaxRecordType("judgmenttaxrecord");
		public static readonly TaxRecordType TractTaxRecord = new TaxRecordType("tracttaxrecord");

		private TaxRecordType(string key)
		{
			Add(key, this);
		}
	}
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using MvbaMapper;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData.SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;

using TExtensions = MvbaMapper.TExtensions;

namespace SuitSystem.Core.Service.EnterpriseData
{

    [RavenDbCollectionName("OneOffEnterprisePropertyAccount")]
	public class OneOffEnterprisePropertyAccount : IHaveStringId, IEquatable<OneOffEnterprisePropertyAccount>, IHaveYearsDue, IHaveBaseTax, IHaveCurrentTotalDue, IHaveNextTotalDue, IBTotalsPropertyAccount, IHaveFieldsThatTheClientDoesNotHave, IHaveTaxRecordsAndNonClientTaxRecords, IHaveTaxRecords, IHavePreservableFields, ICanChangeMvbaAndClientFields, IHaveAccountHashes, IHaveLegalStatusData, IHaveAccountData, IHaveLoadedFromRavenDb
	{
        private List<TaxRecord> _taxRecords;
        private List<PropertyAccountHistory> _history;
        private List<PropertyAccountHold> _holds;
        [CanBeNull]
        private Owner _taxRollOwner;
        /// <summary>
		/// ignored by ravendb serialization but not by ours
		/// </summary>
		[JsonIgnore]
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public StringBuilder Log { get; set; }

		public void EliminatedBy(string reason)
        {
            Log?.AppendLine(AccountNumber + " eliminated - " + reason);
        }

		public string SitusAddressSource { get; private set; }
		[NotNull]
        public string AccountNumber { get; set; } = "";
        public string BankruptcyInformationSource { get; private set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string BTotalsBucket { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketAdLitigation { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketBankruptcy { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketCause { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketExempt { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketHalfPay { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketHardship { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketHomesteadPayout { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketInsolvent { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketJudgment { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketOther { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketOver65 { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketPayoutAgreement { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketQuarterPay { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketReturn { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool BTotalsBucketTrustProperty { get; set; }
		public string ClientBankruptcyCaseNumber { get; private set; }
		public DateTime? ClientJudgmentDate { get; private set; }
		public string ClientSuitCauseNumber { get; private set; }
		public decimal CurrentDelinquentBaseTax
		{
			get { return SubjurisdictionTotals.Sum(x => x.CurrentDelinquentBaseTax); }
		}

		public decimal CurrentDelinquentTotalDue
		{
			get { return SubjurisdictionTotals.Sum(x => x.CurrentDelinquentTotalDue); }
		}

		[NotNull]
		public List<int> CurrentDelinquentYearsDue
		{
			get { return SubjurisdictionTotals.SelectMany(x => x.CurrentDelinquentYearsDue).Distinct().ToList(); }
		}
		public DateTime? CurrentDueDate => SubjurisdictionTotals.FirstOrDefault()?.CurrentDueDate;
		// note: order matters for deserialization, MvbaOwner must be physically before CurrentOwner in the file
		public Owner MvbaOwner { get; set; }
        // note: order matters for deserialization, TaxRollOwner must be physically before CurrentOwner in the file
        // ReSharper disable once NotNullMemberIsNotInitialized
        public Owner TaxRollOwner
        {
            get => _taxRollOwner ?? (_taxRollOwner = new Owner());
            set => _taxRollOwner = value;
        }
        [NotNull]
        public Owner CurrentOwner => MvbaOwner ?? TaxRollOwner;
		public decimal CurrentWorkableBaseTax
		{
			get { return SubjurisdictionTotals.Sum(x => x.CurrentWorkableBaseTax); }
		}
		public decimal CurrentWorkableDelinquentBaseTax
		{
			get { return SubjurisdictionTotals.Sum(x => x.CurrentWorkableDelinquentBaseTax); }
		}
		public decimal CurrentWorkableDelinquentTotalDue
		{
			get { return SubjurisdictionTotals.Sum(x => x.CurrentWorkableDelinquentTotalDue); }
		}
		[NotNull]
		public List<int> CurrentWorkableDelinquentYearsDue
		{
			get { return SubjurisdictionTotals.SelectMany(x => x.CurrentWorkableDelinquentYearsDue).Distinct().ToList(); }
		}
		public decimal CurrentWorkableTotalDue
		{
			get { return SubjurisdictionTotals.Sum(x => x.CurrentWorkableTotalDue); }
		}
		[NotNull]
		public List<int> CurrentWorkableYearsDue
		{
			get { return SubjurisdictionTotals.SelectMany(x => x.CurrentWorkableYearsDue).Distinct().ToList(); }
		}

        [CanBeNull]
        public DateTime? DateFiled
		{
			get
			{
				if (History.Count == 0)
				{
					return null;
				}

				if (string.IsNullOrEmpty(GetSuitCauseNumber()))
				{
					return null;
				}

				// ReSharper disable once AssignNullToNotNullAttribute
				var suitFiled = History
					.Where(x => !string.IsNullOrEmpty(x.Description))
					.OrderByDescending(x => x.EventDate)
					.FirstOrDefault(x => x.Description?.StartsWith("Suit Filed", StringComparison.CurrentCultureIgnoreCase) ?? false);

                return suitFiled?.EventDate;
			}
		}
		public string GeoNumber { get; set; }

		public int Hash => GetHashCode();

		public bool HasValidOwnerName => !string.IsNullOrEmpty(CurrentOwner.Name) && !CurrentOwner.Name.Equals("UNK", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.Equals("EXEMPT", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.Equals("ZZZ UNKNOWN OWNER", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.Equals("RECORD OWNER", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.Equals("UNRENDERED", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.StartsWith("BLANK NAME FIELD", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.StartsWith("UNKNOWN", StringComparison.CurrentCultureIgnoreCase) && CurrentOwner.Address?.IsValid == true;
		public int HistoryHash => PropertyAccount.GetHistoryHash(History);
		[NotNull]
		public List<string> HoldKeys
		{
			get { return Holds.Select(x => x.HoldKey).ToList(); }
		}

		public int HoldsHash => PropertyAccount.GetHoldsHash(Holds);
		public bool IsCurrentDelinquent
		{
			get { return TaxRecords.Any(x => x.IsCurrentDelinquent); }
		}
		public bool IsNextDelinquent
		{
			get { return TaxRecords.Any(x => x.IsNextDelinquent); }
		}
		public bool IsQuarterPayAccount
		{
			get
			{
				if (TaxRecords.Any() != true)
				{
					return false;
				}

				return TaxRecords.Any(x => x.PaidIndicator == PaidIndicatorType.Quarter.Key);
			}
		}

		public bool IsQuarterPayCurrentYearAccount
		{
			get
			{
				if (TaxRecords.Any() != true)
				{
					return false;
				}

				var currentTaxYear = IoCUtility.GetInstance<IMediator>().CurrentDate().GetCurrentTaxYear();
				return TaxRecords
					.Where(x => x.TaxYear == currentTaxYear)
					.Any(x => x.PaidIndicator == PaidIndicatorType.Quarter.Key);
			}
		}

		public string JurisdictionKey { get; set; }
		public string LegalDescription { get; set; }
		public string MvbaBankruptcyCaseNumber { get; private set; }
		public DateTime? MvbaJudgmentDate { get; private set; }
		public string MvbaSuitCauseNumber { get; private set; }

		public decimal NextDelinquentBaseTax
		{
			get { return SubjurisdictionTotals.Sum(x => x.NextDelinquentBaseTax); }
		}

		public decimal NextDelinquentTotalDue
		{
			get { return SubjurisdictionTotals.Sum(x => x.NextDelinquentTotalDue); }
		}

		[NotNull]
		public List<int> NextDelinquentYearsDue
		{
			get { return SubjurisdictionTotals.SelectMany(x => x.NextDelinquentYearsDue).Distinct().ToList(); }
		}
		public DateTime? NextDueDate => SubjurisdictionTotals.FirstOrDefault()?.NextDueDate;
		public decimal NextWorkableBaseTax
		{
			get { return SubjurisdictionTotals.Sum(x => x.NextWorkableBaseTax); }
		}
		public decimal NextWorkableDelinquentBaseTax
		{
			get { return SubjurisdictionTotals.Sum(x => x.NextWorkableDelinquentBaseTax); }
		}
		public decimal NextWorkableDelinquentTotalDue
		{
			get { return SubjurisdictionTotals.Sum(x => x.NextWorkableDelinquentTotalDue); }
		}
		[NotNull]
		public List<int> NextWorkableDelinquentYearsDue
		{
			get { return SubjurisdictionTotals.SelectMany(x => x.NextWorkableDelinquentYearsDue).Distinct().ToList(); }
		}
		public decimal NextWorkableTotalDue
		{
			get { return SubjurisdictionTotals.Sum(x => x.NextWorkableTotalDue); }
		}
		[NotNull]
		public List<int> NextWorkableYearsDue
		{
			get { return SubjurisdictionTotals.SelectMany(x => x.NextWorkableYearsDue).Distinct().ToList(); }
		}
		public Common.Messaging.SuitSystem.Messages.DataLoad OneOffDataLoad { get; set; }
		/// <summary>
		/// when the account was added or last changed as part of the dataload process
		/// </summary>
		[CanBeNull]
        public Address OwnerAddress => CurrentOwner.Address;
		[NotNull]
        public string OwnerKey => CurrentOwner.Key;
		[CanBeNull]
        public string OwnerName => CurrentOwner.Name;
		public Common.Messaging.SuitSystem.Messages.DataLoad PrimaryDataLoad { get; set; }
		/// <summary>
		/// when the account was added or last changed as part of the dataload process
		/// </summary>
		public DateTime? LastUpdatedByClient => PrimaryDataLoad?.FileDate;
        public DateTime? DateRemovedByClient { get; set; }
		public bool HasCauseNumber => !string.IsNullOrEmpty(GetSuitCauseNumber());
		public string PropertyType { get; set; }
		public DateTime? ReturnDate => CurrentOwner.Address?.ReturnDate;
		public Address SitusAddressForIndex => GetSitusAddress();

		[CanBeNull]
		public List<string> SubjurisdictionKeys
		{
			get { return TaxRecords.Select(x => x.SubjurisdictionKey).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithCurrentDelinquentTaxes
		{
			get { return TaxRecords.Where(x => x.IsCurrentDelinquent).Select(x => x.SubjurisdictionKey).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithCurrentWorkingTotalDue
		{
			get { return TaxRecords.Where(x => x.CurrentFeeDue > 0M).GroupBy(x => x.SubjurisdictionKey).Select(x => x.Key).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithNextDelinquentTaxes
		{
			get { return TaxRecords.Where(x => x.IsNextDelinquent).Select(x => x.SubjurisdictionKey).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithNextWorkingTotalDue
		{
			get { return TaxRecords.Where(x => x.NextFeeDue > 0M).GroupBy(x => x.SubjurisdictionKey).Select(x => x.Key).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithNonZeroCurrentTotalDue
		{
			get { return SubjurisdictionTotals.Where(y => y.CurrentTotalDue > 0M).Select(x => x.SubjurisdictionKey).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithNonZeroNextTotalDue
		{
			get { return SubjurisdictionTotals.Where(y => y.NextTotalDue > 0M).Select(x => x.SubjurisdictionKey).Distinct().ToList(); }
		}
		public string SuitInformationSource { get; private set; }
		public int TaxRollOwnerHash => TaxRollOwner.Hash;

		public string BankruptcyCaseNumberForIndex => GetBankruptcyCaseNumber();

        [NotNull]
        public List<PropertyAccountHold> Holds
        {
            get => _holds ?? (_holds = new List<PropertyAccountHold>());
            set => _holds = value;
        }
        public DateTime? JudgmentDateForIndex => GetJudgmentDate();

		public string SuitCauseNumberForIndex => GetSuitCauseNumber();

        public List<TaxRecord> TaxRecords
        {
            get => _taxRecords ?? (_taxRecords = new List<TaxRecord>());
            set => _taxRecords = value;
        }

        public bool Equals(OneOffEnterprisePropertyAccount @new)
		{
			if (@new is null)
			{
				return false;
			}

			// simple objects
			if (AccountNumber != @new.AccountNumber ||
			    OwnerName != @new.OwnerName ||
			    MvbaBankruptcyCaseNumber != @new.MvbaBankruptcyCaseNumber ||
			    ClientBankruptcyCaseNumber != @new.ClientBankruptcyCaseNumber ||
			    BankruptcyInformationSource != @new.BankruptcyInformationSource ||
			    Comments != @new.Comments ||
			    GeoNumber != @new.GeoNumber ||
			    MvbaJudgmentDate != @new.MvbaJudgmentDate ||
			    ClientJudgmentDate != @new.ClientJudgmentDate ||
			    LegalDescription != @new.LegalDescription ||
			    LegalInfoSource != @new.LegalInfoSource ||
			    PropertyType != @new.PropertyType ||
			    MvbaSuitCauseNumber != @new.MvbaSuitCauseNumber ||
			    ClientSuitCauseNumber != @new.ClientSuitCauseNumber ||
			    SuitInformationSource != @new.SuitInformationSource ||
			    SitusAddressSource != @new.SitusAddressSource)
			{
				return false;
			}

			// collections have stuff or not
			if (History.Count != @new.History.Count ||
			    Holds.Count != @new.Holds.Count ||
			    TaxRecords.Count != @new.TaxRecords.Count ||
			    LegalInfo is null != @new.LegalInfo is null)
			{
				return false;
			}

			if (LegalInfo?.Equals(@new.LegalInfo) == false)
			{
				return false;
			}

			// collections have same counts
			if (History.Count != @new.History.Count ||
			    Holds.Count != @new.Holds.Count ||
			    TaxRecords.Count != @new.TaxRecords.Count)
			{
				return false;
			}

			// Addresses exist or not
			if (MvbaOwner is null != @new.MvbaOwner is null ||
			    MvbaSitusAddress is null != @new.MvbaSitusAddress is null ||
			    ClientSitusAddress is null != @new.ClientSitusAddress is null)
			{
				return false;
			}

			// addresses have same data
			if (!(MvbaOwner is null) && !(@new.MvbaOwner is null))
			{
				if (MvbaOwner.Name != @new.MvbaOwner.Name)
				{
					return false;
				}

				var hasAddress = !(MvbaOwner.Address is null);
				var otherHasAddress = !(@new.MvbaOwner.Address is null);
				if (hasAddress != otherHasAddress)
				{
					return false;
				}

				// alphabetical
				if (hasAddress)
				{
					if (MvbaOwner.Address.AddressType != @new.MvbaOwner.Address.AddressType ||
					    MvbaOwner.Address.CareOf != @new.MvbaOwner.Address.CareOf ||
					    MvbaOwner.Address.City != @new.MvbaOwner.Address.City ||
					    MvbaOwner.Address.EffectiveDate != @new.MvbaOwner.Address.EffectiveDate ||
					    MvbaOwner.Address.ReturnDate != @new.MvbaOwner.Address.ReturnDate ||
					    MvbaOwner.Address.State != @new.MvbaOwner.Address.State ||
					    MvbaOwner.Address.Street != @new.MvbaOwner.Address.Street ||
					    MvbaOwner.Address.ZipCode != @new.MvbaOwner.Address.ZipCode ||
					    MvbaOwner.Address.ZipPlus != @new.MvbaOwner.Address.ZipPlus)
					{
						return false;
					}
				}
			}

			{
				if (TaxRollOwner.Name != @new.TaxRollOwner.Name)
				{
					return false;
				}

				var hasAddress = !(TaxRollOwner.Address is null);
				var otherHasAddress = !(@new.TaxRollOwner.Address is null);
				if (hasAddress != otherHasAddress)
				{
					return false;
				}

				// alphabetical
				if (hasAddress)
				{
					if (TaxRollOwner.Address.AddressType != @new.TaxRollOwner.Address.AddressType ||
					    TaxRollOwner.Address.CareOf != @new.TaxRollOwner.Address.CareOf ||
					    TaxRollOwner.Address.City != @new.TaxRollOwner.Address.City ||
					    TaxRollOwner.Address.EffectiveDate != @new.TaxRollOwner.Address.EffectiveDate ||
					    TaxRollOwner.Address.ReturnDate != @new.TaxRollOwner.Address.ReturnDate ||
					    TaxRollOwner.Address.State != @new.TaxRollOwner.Address.State ||
					    TaxRollOwner.Address.Street != @new.TaxRollOwner.Address.Street ||
					    TaxRollOwner.Address.ZipCode != @new.TaxRollOwner.Address.ZipCode ||
					    TaxRollOwner.Address.ZipPlus != @new.TaxRollOwner.Address.ZipPlus)
					{
						return false;
					}
				}
			}

			var mvbaSitusAddress = MvbaSitusAddress;
			if (!(mvbaSitusAddress is null))
			{
				// alphabetical
				// ReSharper disable once PossibleNullReferenceException
				var newMvbaSitusAddress = @new.MvbaSitusAddress;
				if (newMvbaSitusAddress is null)
				{
					return false;
				}
				if (mvbaSitusAddress.AddressType != newMvbaSitusAddress.AddressType ||
				    mvbaSitusAddress.CareOf != newMvbaSitusAddress.CareOf ||
				    mvbaSitusAddress.City != newMvbaSitusAddress.City ||
				    mvbaSitusAddress.EffectiveDate != newMvbaSitusAddress.EffectiveDate ||
				    mvbaSitusAddress.ReturnDate != newMvbaSitusAddress.ReturnDate ||
				    mvbaSitusAddress.State != newMvbaSitusAddress.State ||
				    mvbaSitusAddress.Street != newMvbaSitusAddress.Street ||
				    mvbaSitusAddress.ZipCode != newMvbaSitusAddress.ZipCode ||
				    mvbaSitusAddress.ZipPlus != newMvbaSitusAddress.ZipPlus)
				{
					return false;
				}
			}

			var clientSitusAddress = ClientSitusAddress;
			if (!(clientSitusAddress is null))
			{
				// alphabetical
				// ReSharper disable once PossibleNullReferenceException
				var newClientSitusAddress = @new.ClientSitusAddress;
				if (newClientSitusAddress is null)
				{
					return false;
				}
				if (clientSitusAddress.AddressType != newClientSitusAddress.AddressType ||
				    clientSitusAddress.CareOf != newClientSitusAddress.CareOf ||
				    clientSitusAddress.City != newClientSitusAddress.City ||
				    clientSitusAddress.EffectiveDate != newClientSitusAddress.EffectiveDate ||
				    clientSitusAddress.ReturnDate != newClientSitusAddress.ReturnDate ||
				    clientSitusAddress.State != newClientSitusAddress.State ||
				    clientSitusAddress.Street != newClientSitusAddress.Street ||
				    clientSitusAddress.ZipCode != newClientSitusAddress.ZipCode ||
				    clientSitusAddress.ZipPlus != newClientSitusAddress.ZipPlus)
				{
					return false;
				}
			}

			// collections have same contents
			if (History.Count > 0)
			{
				// ReSharper disable once PossibleInvalidOperationException
				if (History.Synchronize(@new.History,
					x => x.EventDate.Value,
					(prevHist, newHist) =>
					{
						// alphabetical
						if (prevHist.CreateDate != newHist.CreateDate ||
						    prevHist.DeletedDate != newHist.DeletedDate ||
						    prevHist.Description != newHist.Description ||
						    prevHist.TypeCode != newHist.TypeCode)
						{
							return false;
						}

						return true;
					}).Any(x => x.Status != SynchronizationStatus.Unchanged))
				{
					return false;
				}
			}

			if (Holds.Count > 0)
			{
				// ReSharper disable once PossibleInvalidOperationException
				if (Holds.Synchronize(@new.Holds,
					x => x.Date,
					(prevHold, newHold) =>
					{
						// alphabetical
						if (prevHold.AlteringUser != newHold.AlteringUser ||
						    prevHold.Date != newHold.Date ||
						    prevHold.HoldKey != newHold.HoldKey)
						{
							return false;
						}

						return true;
					}).Any(x => x.Status != SynchronizationStatus.Unchanged))
				{
					return false;
				}
			}

			if (TaxRecords.Count > 0)
			{
				// ReSharper disable once PossibleInvalidOperationException
				if (TaxRecords.Synchronize(@new.TaxRecords,
					x => x.Key,
					(prevTaxRec, newTaxRec) =>
					{
						// alphabetical
						if (prevTaxRec.BaseTax != newTaxRec.BaseTax ||
						    prevTaxRec.CancelIndicator != newTaxRec.CancelIndicator ||
						    prevTaxRec.DelinquencyDate != newTaxRec.DelinquencyDate ||
						    prevTaxRec.InterestSinkingTax != newTaxRec.InterestSinkingTax ||
						    prevTaxRec.MaintenanceOperationsTax != newTaxRec.MaintenanceOperationsTax ||
						    prevTaxRec.PaidIndicator != newTaxRec.PaidIndicator ||
						    prevTaxRec.RollbackIndicator != newTaxRec.RollbackIndicator ||
						    prevTaxRec.SubjurisdictionKey != newTaxRec.SubjurisdictionKey ||
						    prevTaxRec.CurrentDueDate != newTaxRec.CurrentDueDate ||
						    prevTaxRec.CurrentPenaltyDue != newTaxRec.CurrentPenaltyDue ||
						    prevTaxRec.CurrentInterestDue != newTaxRec.CurrentInterestDue ||
						    prevTaxRec.CurrentFeeSource != newTaxRec.CurrentFeeSource ||
						    prevTaxRec.CurrentFeeDue != newTaxRec.CurrentFeeDue ||
						    prevTaxRec.CurrentTotalDue != newTaxRec.CurrentTotalDue ||
						    prevTaxRec.NextDueDate != newTaxRec.NextDueDate ||
						    prevTaxRec.NextPenaltyDue != newTaxRec.NextPenaltyDue ||
						    prevTaxRec.NextInterestDue != newTaxRec.NextInterestDue ||
						    prevTaxRec.NextFeeSource != newTaxRec.NextFeeSource ||
						    prevTaxRec.NextFeeDue != newTaxRec.NextFeeDue ||
						    prevTaxRec.NextTotalDue != newTaxRec.NextTotalDue ||
						    prevTaxRec.TaxYear != newTaxRec.TaxYear)
						{
							return false;
						}

						return true;
					}).Any(x => x.Status != SynchronizationStatus.Unchanged))
				{
					return false;
				}
			}

			return true;
		}

		public decimal BaseTax
		{
			get { return SubjurisdictionTotals.Sum(x => x.BaseTax); }
		}
		public decimal CurrentTotalDue
		{
			get { return SubjurisdictionTotals.Sum(x => x.CurrentTotalDue); }
		}

        [CanBeNull]
        public string EnterprisePropertyAccountId { get; set; }

        public void EnsureHasEnterprisePropertyAccountId(bool useRandomIfNew = false)
        {
            if (!(EnterprisePropertyAccountId is null))
            {
                return;
            }
            if (((IHaveLoadedFromRavenDb)this).IsLoadedFromRavenDb || !useRandomIfNew)
            {
                // was loaded from ravendb but doesn't have EnterprisePropertyAccountId, 
                // so EnterprisePropertyAccountId should be legacy version
                EnterprisePropertyAccountId = EnterprisePropertyAccount.CreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber);
            }
            else
            {
                // new object, use random identifier
                EnterprisePropertyAccountId = IoCUtility.GetInstance<IMediator>().Send(new GetNewOneOffEnterprisePropertyAccountControlNumber.Request()).Result;
            }
        }
        public decimal NextTotalDue
		{
			get { return SubjurisdictionTotals.Sum(x => x.NextTotalDue); }
		}

		public Address MvbaSitusAddress { get; private set; }
		public Address ClientSitusAddress { get; private set; }

		public Address GetSitusAddress()
		{
			return SitusAddressSource == InformationSource.TaxOfficeKey ? ClientSitusAddress : MvbaSitusAddress;
		}

		public void SetSitusAddress(Address situsAddress, InformationSource situsAddressSource)
		{
			SetSitusAddress(situsAddress, situsAddressSource.Key);
		}

		public void SetSitusAddress(Address situsAddress, string situsAddressSource)
		{
			SetSitusAddressInternal(situsAddress, situsAddressSource);
		}

		private void SetSitusAddressInternal(Address situsAddress, string situsAddressSource)
		{
			if (!InformationSource.IsMvba(situsAddressSource))
			{
				if (SitusAddressSource is null)
				{
					SitusAddressSource = InformationSource.TaxOfficeKey;
				}
				if (situsAddress is null)
				{
					ClientSitusAddress = null;
					return;
				}

				var temp = situsAddress.MapTo<Address>();
				temp.AddressType = InformationSource.TaxOfficeKey;
				ClientSitusAddress = temp;
			}
			else // is mvba
			{
				SitusAddressSource = InformationSource.MvbaKey;
				if (situsAddress is null)
				{
					MvbaSitusAddress = null;
					return;
				}

				var temp = situsAddress.MapTo<Address>();
				temp.AddressType = InformationSource.MvbaKey;
				MvbaSitusAddress = temp;
			}
		}

		public string GetBankruptcyCaseNumber()
		{
			return BankruptcyInformationSource == InformationSource.TaxOfficeKey ? ClientBankruptcyCaseNumber : MvbaBankruptcyCaseNumber;
		}

		public DateTime? GetJudgmentDate()
		{
			return SuitInformationSource == InformationSource.TaxOfficeKey ? ClientJudgmentDate : MvbaJudgmentDate;
		}

		public string GetSuitCauseNumber()
		{
			return SuitInformationSource == InformationSource.TaxOfficeKey ? ClientSuitCauseNumber : MvbaSuitCauseNumber;
		}

		public string Id
        {
            get
            {
                EnsureHasEnterprisePropertyAccountId();
                return EnterprisePropertyAccountId.ToFullyQualifiedRavenDbId<OneOffEnterprisePropertyAccount>();
            }
        }
        [NotNull]
        // ReSharper disable once MemberCanBePrivate.Global
        public IList<SubjurisdictionTotal> SubjurisdictionTotals
		{
			get
			{
				return TaxRecords
                    .GroupBy(x => x.SubjurisdictionKey)
					.Select(EnterprisePropertyAccount.GetSubjurisdictionTotal)
                    .ToList();
			}
		}


        [CanBeNull]
		public List<TaxRecord> NonClientTaxRecords { get; set; }

		[NotNull]
		public List<int> YearsDue
		{
			get { return SubjurisdictionTotals.SelectMany(x => x.YearsDue).Distinct().ToList(); }
		}
        public string Comments
        {
            get
            {
                if (History.Count == 0)
                {
                    return "";
                }

                var historyOrderedByCreateDateDescending = History
                    .Where(x => !x.DeletedDate.HasValue)
                    .OrderByDescending(y => y.CreateDate)
                    .ToList();
                var comment = historyOrderedByCreateDateDescending.FirstOrDefault(y => y.TypeCode == PropertyAccountHistoryType.Comment.Description);
                return comment?.Description;
            }
        }
        [NotNull]
        public List<PropertyAccountHistory> History
        {
            get => _history ?? (_history = new List<PropertyAccountHistory>());
            set => _history = value;
        }
        public LegalInfo LegalInfo { get; set; }

		/// <summary>
		/// type: InformationSource
		/// </summary>
		// ReSharper disable once UnusedAutoPropertyAccessor.Local
		public string LegalInfoSource { get; private set; }

		public override int GetHashCode()
		{
			var hashTaxRecords = new List<TaxRecord>();
			if (TaxRecords.Count > 0)
			{
				hashTaxRecords.AddRange(TaxRecords);
			}

			if (!(NonClientTaxRecords is null))
			{
				hashTaxRecords.AddRange(NonClientTaxRecords);
			}

			return PropertyAccount.GetHash(AccountNumber, GeoNumber, MvbaJudgmentDate, 
				ClientJudgmentDate,
				LegalDescription, LegalInfo, LegalInfoSource, 
				TaxRollOwner, PropertyType, MvbaSitusAddress, ClientSitusAddress, 
				SitusAddressSource, hashTaxRecords, JurisdictionKey,
				EnterprisePropertyAccountId, MvbaBankruptcyCaseNumber, 
				ClientBankruptcyCaseNumber, BankruptcyInformationSource, MvbaOwner, 
				MvbaSuitCauseNumber, ClientSuitCauseNumber, SuitInformationSource);
		}


		public void SetBankruptcyCaseNumber(string bankruptcyCaseNumber, InformationSource bankruptcyCaseNumberSource)
		{
			SetBankruptcyCaseNumber(bankruptcyCaseNumber, bankruptcyCaseNumberSource.Key);
		}

		public void SetBankruptcyCaseNumber(string bankruptcyCaseNumber, string bankruptcyCaseNumberSource)
		{
			SetBankruptcyCaseNumberInternal(bankruptcyCaseNumber, bankruptcyCaseNumberSource);
		}

		private void SetBankruptcyCaseNumberInternal(string bankruptcyCaseNumber, string bankruptcyCaseNumberSource)
		{
			var newValue = bankruptcyCaseNumber?.Trim().EmptyToNull();
			if (!InformationSource.IsMvba(bankruptcyCaseNumberSource))
			{
				ClientBankruptcyCaseNumber = newValue;
				if (BankruptcyInformationSource is null)
				{
					BankruptcyInformationSource = InformationSource.TaxOfficeKey;
				}
			}
			else
			{
				MvbaBankruptcyCaseNumber = newValue;
				BankruptcyInformationSource = InformationSource.MvbaKey;
			}
		}

		public void SetJudgmentDate(DateTime? judgmentDate, InformationSource judgmentDateSource)
		{
			SetJudgmentDate(judgmentDate, judgmentDateSource.Key);
		}

		public void SetJudgmentDate(DateTime? judgmentDate, string judgmentDateSource)
		{
			SetJudgmentDateInternal(judgmentDate, judgmentDateSource);
		}

		private void SetJudgmentDateInternal(DateTime? judgmentDate, string judgmentDateSource)
		{
			if (!InformationSource.IsMvba(judgmentDateSource))
			{
				ClientJudgmentDate = judgmentDate;
				if (SuitInformationSource is null)
				{
					SuitInformationSource = InformationSource.TaxOfficeKey;
				}
			}
			else
			{
				MvbaJudgmentDate = judgmentDate;
				SuitInformationSource = InformationSource.MvbaKey;
			}
		}

		public void SetSuitCauseNumber(string suitCauseNumber, InformationSource suitCauseNumberSource)
		{
			SetSuitCauseNumber(suitCauseNumber, suitCauseNumberSource.Key);
		}

		public void SetSuitCauseNumber(string suitCauseNumber, string suitCauseNumberSource)
		{
			SetSuitCauseNumberInternal(suitCauseNumber, suitCauseNumberSource);
		}

		private void SetSuitCauseNumberInternal(string suitCauseNumber, string suitCauseNumberSource)
		{
			var newValue = suitCauseNumber?.Trim().EmptyToNull();
			if (!InformationSource.IsMvba(suitCauseNumberSource))
			{
				ClientSuitCauseNumber = newValue;
				if (SuitInformationSource is null)
				{
					SuitInformationSource = InformationSource.TaxOfficeKey;
				}
			}
			else
			{
				MvbaSuitCauseNumber = newValue;
				SuitInformationSource = InformationSource.MvbaKey;
			}
		}

		public TDestination MapTo<TDestination>(params Expression<Func<TDestination, object>>[] propertiesToIgnore)
			where TDestination : class, new()
		{
			var namesOfPropertiesToIgnore = propertiesToIgnore.Select(Reflection.GetPropertyName).ToHashSet();
			var result = TExtensions.MapTo(this, propertiesToIgnore); // don't change the original's calculations BUGZ 44663

			if (result is ICanChangeMvbaAndClientFields mvbaAndClientFields)
			{
				MapMvbaAndClientFields(namesOfPropertiesToIgnore, mvbaAndClientFields);
				return result;
			}

			var properties = typeof(TDestination).GetProperties(BindingFlags.Instance|BindingFlags.Public);
			var property = properties.FirstOrDefault(x => x.Name == "BankruptcyCaseNumber");
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(string))
			{
				property.SetValue(result, GetBankruptcyCaseNumber());
			}

			property = properties.FirstOrDefault(x => x.Name == "JudgmentDate");
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(DateTime?))
			{
				property.SetValue(result, GetJudgmentDate());
			}

			property = properties.FirstOrDefault(x => x.Name == nameof(LegalInfo));
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(LegalInfo))
			{
				property.SetValue(result, LegalInfo);
			}

			property = properties.FirstOrDefault(x => x.Name == "SitusAddress");
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(Address))
			{
				property.SetValue(result, GetSitusAddress());
			}

			property = properties.FirstOrDefault(x => x.Name == "SuitCauseNumber");
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(string))
			{
				property.SetValue(result, GetSuitCauseNumber());
			}

			return result;
		}

		private void MapMvbaAndClientFields(ICollection<string> namesOfPropertiesToIgnore, ICanChangeMvbaAndClientFields epa)
		{
			if (!namesOfPropertiesToIgnore.Contains("BankruptcyCaseNumber"))
			{
				epa.SetBankruptcyCaseNumber(ClientBankruptcyCaseNumber, InformationSource.TaxOffice);
				if (!(MvbaBankruptcyCaseNumber is null) || !(BankruptcyInformationSource is null) && BankruptcyInformationSource != InformationSource.TaxOfficeKey)
				{
					epa.SetBankruptcyCaseNumber(MvbaBankruptcyCaseNumber, InformationSource.MVBA);
				}
			}

			if (!namesOfPropertiesToIgnore.Contains("JudgmentDate"))
			{
				epa.SetJudgmentDate(ClientJudgmentDate, InformationSource.TaxOffice);
				if (MvbaJudgmentDate.HasValue || !(SuitInformationSource is null) && SuitInformationSource != InformationSource.TaxOfficeKey)
				{
					epa.SetJudgmentDate(MvbaJudgmentDate, InformationSource.MVBA);
				}
			}

			if (!namesOfPropertiesToIgnore.Contains(nameof(LegalInfo)))
			{
				epa.LegalInfo = LegalInfo;
			}

			if (!namesOfPropertiesToIgnore.Contains("SitusAddress"))
			{
				epa.SetSitusAddress(ClientSitusAddress, InformationSource.TaxOffice);
				if (!(MvbaSitusAddress is null))
				{
					epa.SetSitusAddress(MvbaSitusAddress, InformationSource.MVBA);
				}
			}

			if (!namesOfPropertiesToIgnore.Contains("SuitCauseNumber"))
			{
				epa.SetSuitCauseNumber(ClientSuitCauseNumber, InformationSource.TaxOffice);
				if (!(MvbaSuitCauseNumber is null) || !(SuitInformationSource is null) && SuitInformationSource != InformationSource.TaxOfficeKey)
				{
					epa.SetSuitCauseNumber(MvbaSuitCauseNumber, InformationSource.MVBA);
				}
			}
        }

        /// <summary>
        /// set if this object was loaded from ravendb
        /// </summary>
        [JsonIgnore]
        bool IHaveLoadedFromRavenDb.IsLoadedFromRavenDb { get; set; }
        public DateTime? DateAdded { get; set; }
    }
}
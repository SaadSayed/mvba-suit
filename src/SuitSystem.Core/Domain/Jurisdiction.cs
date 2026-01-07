using System;
using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Collections;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

using static SuitSystem.Core.Persistence.RavenDb.DataloadSearchIndex;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Jurisdiction : KeyEntity<Jurisdiction>, IDisplayOrder
    {
        public static readonly string DataloadStatus_Purged = "PURGED";
        public static readonly string DataloadStatus_Offline = "OFFLINE";

        [CanBeNull]
        private IList<JurisdictionBTotalsBucketPriority> _bTotalPriorities;
        [CanBeNull]
        private Dataload _dataLoad;
        [CanBeNull]
        private IList<User> _dataloadNotificationRecipients;
		private int _displayOrderNumber;
        [CanBeNull]
        private IList<Entity> _entities;
        [CanBeNull]
        private IList<County> _filingCounties;
        [CanBeNull]
        private IList<JurisdictionPropertyType> _jurisdictionPropertyTypes;
        [CanBeNull]
        private Dataload _oneOffDataLoad;
        [CanBeNull]
        private IList<Subjurisdiction> _subjurisdictions;
        [CanBeNull]
        private IList<User> _summaryReportRecipients;
        [CanBeNull]
        private IPersistentList<JurisdictionBTotalsBucketPriority> _wrappedBTotalPriorities;
        [CanBeNull]
        private IPersistentList<User> _wrappedDataloadNotificationRecipients;
        [CanBeNull]
        private IPersistentList<Entity> _wrappedEntities;
        [CanBeNull]
        private IPersistentList<County> _wrappedFilingCounties;
        [CanBeNull]
        private IPersistentList<JurisdictionPropertyType> _wrappedJurisdictionPropertyTypes;
        [CanBeNull]
        private IPersistentList<Subjurisdiction> _wrappedSubjurisdictions;
        [CanBeNull]
        private IPersistentList<User> _wrappedSummaryReportRecipients;
        [CanBeNull]
        private string _dataLoadKey;

        [NotNull]
        public virtual IEnumerable<Subjurisdiction> ActiveSubjurisdictions
		{
			get { return Subjurisdictions.Where(x => x.Active); }
		}
        [CanBeNull]
        public virtual Address AlternateAddress { get; set; }
        [CanBeNull]
        public virtual Address BankruptcyReturnAddress { get; set; }
		[NotNull]
		public virtual IList<JurisdictionBTotalsBucketPriority> BTotalPriorities => (_wrappedBTotalPriorities ?? (_wrappedBTotalPriorities = SetupBeforeAndAfterActions(_bTotalPriorities)))
			.SetInternalList(_bTotalPriorities = _bTotalPriorities ?? new List<JurisdictionBTotalsBucketPriority>());
		[CanBeNull]
        public virtual BaseTaxType BaseTaxType { get; set; }
		[CanBeNull]
        public virtual Office BranchOffice { get; set; }

		[NotNull]
		public virtual IList<County> FilingCounties => (_wrappedFilingCounties ?? (_wrappedFilingCounties = _filingCounties.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_filingCounties = _filingCounties ?? new List<County>());

		public virtual bool CollectsTitleResearchFee { get; set; }
        [TrimmedValueMaxLength(JurisdictionMap.ContractLongNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string ContractLongName { get; set; } = null; // not null in the db

        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(JurisdictionMap.ContractSortNameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string ContractSortName { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual County County { get; set; } = null; // not null in the db

		public virtual bool CreateTaxSchedule { get; set; }
		public virtual DateTime? DataLoadFileDate => DataLoad?.FileDate;
        [CanBeNull]
		public virtual string DataLoadFileName => DataLoad?.FileName;
        [TrimmedValueMaxLength(JurisdictionMap.DataloadKeyMaxLength)]
        [CanBeNull]
        public virtual string DataLoadKey
        {
            get
            {
                if (_dataLoadKey is null)
                {
                    return null; // not-offline and not-purged b/c we have codes for those states.
                }
                string ravenDbDataloadKey;
                using (var session = IoCUtility.GetInstance<IRavenDbRepository>().OpenSessionForQuery)
                {
                    ravenDbDataloadKey = session.Query<DataloadRow, DataloadSearchIndex>()
                        .Where(x => x.JurisdictionKey == Key)
                        .Where(x=> !x.Purged)
                        .OrderByDescending(x => x.DateReceived)
                        .FirstOrDefault()?.Key;
                }

                _dataLoadKey = ravenDbDataloadKey??_dataLoadKey;
                return _dataLoadKey;
            }
            set => _dataLoadKey = value;
        }

        public virtual bool HasDataloadKey
        {
            get
            {
                var dataloadKey = DataLoadKey;
                if (_dataLoadKey is null)
                {
                    return false;
                }

                if (dataloadKey == DataloadStatus_Offline || dataloadKey == DataloadStatus_Purged)
                {
                    return false;
                }

                return true;
            }
        }

        [NotNull]
		public virtual IList<Entity> Entities => (_wrappedEntities ?? (_wrappedEntities = SetupBeforeAndAfterActions(_entities)))
			.SetInternalList(_entities = _entities ?? new List<Entity>());

        [CanBeNull]
        public virtual Office FieldOffice { get; set; }

		public virtual bool GenerateLisPendens { get; set; }
		public virtual bool Inactive { get; set; }

        [RequiresNonNullValueForPersistence]
        [NaturalKey]
        [TrimmedValueMaxLength(JurisdictionMap.JurisdictionCodeMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string JurisdictionCode { get; set; } = null; // not null in the db
		[NotNull]
		public virtual IList<JurisdictionPropertyType> JurisdictionPropertyTypes => (_wrappedJurisdictionPropertyTypes ?? (_wrappedJurisdictionPropertyTypes = SetupBeforeAndAfterActions(_jurisdictionPropertyTypes)))
			.SetInternalList(_jurisdictionPropertyTypes = _jurisdictionPropertyTypes ?? new List<JurisdictionPropertyType>());
        [CanBeNull]
		public virtual LegalAssistant LegalAssistant { get; set; }
        [CanBeNull]
		public virtual Office LetterheadOffice { get; set; }
        [CanBeNull]
		public virtual Address MailingAddress { get; set; }
		[TrimmedValueMaxLength(JurisdictionMap.MvbaContactPersonMaxLength)]
        [CanBeNull]
		public virtual string MvbaContactPerson { get; set; }
        [CanBeNull]
		public virtual PaymentAddressType PaymentAddressType { get; set; }
        [CanBeNull]
		public virtual Phone Phone { get; set; }
		[TrimmedValueMaxLength(JurisdictionMap.PlaintiffLongNameMaxLength)]
        [CanBeNull]
		public virtual string PlaintiffLongName { get; set; }
        [CanBeNull]
		public virtual Attorney SecondaryAttorney { get; set; }
		[CanBeNull]
		public virtual Attorney SigningAttorney { get; set; }

        [CanBeNull]
        public virtual string DataloadName
		{
			get
			{
                if (!HasDataloadKey)
                {
                    return null;
                }
                var dataLoad = DataLoad;
                if (dataLoad is null)
                {
                    return null;
                }

                if (!(dataLoad.FileName is null))
				{
					return $"{dataLoad.FileDate:MM/dd/yyyy}" + " : " + dataLoad.FileName;
				}

				return $"{dataLoad.FileDate:MM/dd/yyyy}";
			}
		}

		[CanBeNull]
        private Dataload DataLoad
		{
			get
			{
                if (!HasDataloadKey)
				{
					return null;
				}

				return _dataLoad ?? (_dataLoad = IoCUtility.GetInstance<IMediator>().TryGetDataload(DataLoadKey));
			}
		}

        [CanBeNull]
        private Dataload OneOffDataLoad
		{
			get
			{
				if (OneOffDataLoadKey is null)
				{
					return null;
				}

				return _oneOffDataLoad ?? (_oneOffDataLoad = IoCUtility.GetInstance<IMediator>().TryGetDataload(OneOffDataLoadKey));
			}
		}


		[TrimmedValueMaxLength(JurisdictionMap.OneOffDataloadKeyMaxLength)]
        [CanBeNull]
        public virtual string OneOffDataloadName
		{
			get
			{
				if (!(OneOffDataLoad?.FileName is null))
				{
					return $"{OneOffDataLoad.FileDate:MM/dd/yyyy}" + " : " + OneOffDataLoad.FileName;
				}

				return null;
			}
		}

		[TrimmedValueMaxLength(JurisdictionMap.OneOffDataloadKeyMaxLength)]
        [CanBeNull]
        public virtual string OneOffDataLoadKey { get; set; }

		[NotNull]
		public virtual IList<Subjurisdiction> Subjurisdictions => (_wrappedSubjurisdictions ?? (_wrappedSubjurisdictions = SetupBeforeAndAfterActions(_subjurisdictions)))
			.SetInternalList(_subjurisdictions = _subjurisdictions ?? new List<Subjurisdiction>());

		public virtual bool SubjurisdictionsArePlaintiffs { get; set; }
        [CanBeNull]
        public virtual Phone SuitAlternatePhone { get; set; }
		[TrimmedValueMaxLength(JurisdictionMap.AlternatePhoneNumberMaxLength)]
        [CanBeNull]
        public virtual string AlternatePhoneNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(JurisdictionMap.FormatMaxLength)]
        [CanBeNull]
        public virtual string Format { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[CanBeNull]
		public virtual LetterPhoneNumberType DefaultLetterPhoneNumberType { get; set; }
        [CanBeNull]
        public virtual Office SuitContactOffice { get; set; }
		[NotNull]
		public virtual IList<User> SummaryReportRecipients => (_wrappedSummaryReportRecipients ?? (_wrappedSummaryReportRecipients = _summaryReportRecipients.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_summaryReportRecipients = _summaryReportRecipients ?? new List<User>());
		[NotNull]
		public virtual IList<User> DataloadNotificationRecipients => (_wrappedDataloadNotificationRecipients ?? (_wrappedDataloadNotificationRecipients = _dataloadNotificationRecipients.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_dataloadNotificationRecipients = _dataloadNotificationRecipients ?? new List<User>());
        [CanBeNull]
        public virtual CourtesyTitleType TaxCollectorCourtesyTitle { get; set; }
        [CanBeNull]
        [TrimmedValueMaxLength(JurisdictionMap.TaxCollectorNameMaxLength)]
		public virtual string TaxCollectorName { get; set; }
        [CanBeNull]
        [TrimmedValueMaxLength(JurisdictionMap.TaxCollectorSurnameMaxLength)]
		public virtual string TaxCollectorSurname { get; set; }
		[TrimmedValueMaxLength(JurisdictionMap.TaxCollectorTitleMaxLength)]
        [CanBeNull]
		public virtual string TaxCollectorTitle { get; set; }
		[TrimmedValueMaxLength(JurisdictionMap.ContractDateMaxLength)]
        [CanBeNull]
        public virtual string ContractDate { get; set; }
		[CanBeNull]
		public virtual LetterAddressType DefaultLetterheadAddressType { get; set; }
		[CanBeNull]
		public virtual LetterAddressType DefaultReturnAddressType { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[Obsolete("Use LetterTemplate.MaxNumberOfAccountsPerLetter")]
		public virtual int NumberOfAccountsPerLetter { get; set; }
		public virtual bool MayNotice { get; set; }
		public virtual bool Client3311 { get; set; }
		public virtual bool TaxLien { get; set; }
		public virtual decimal? TitleResearchFee { get; set; }
		public virtual bool SendSummaryReportQuarterly { get; set; }
        [CanBeNull]
        public virtual string OneOffDataLoadFileName => OneOffDataLoad?.FileName;
		public virtual DateTime? OneOffDataLoadFileDate => OneOffDataLoad?.FileDate;
        [CanBeNull]
        public virtual TaxCalcRoundingType TaxCalcRoundingType { get; set; }
		public virtual bool TaxCalcCombinePenaltyAndInterest { get; set; }
		public virtual bool TaxCalcRoundMoisFeesSeparately { get; set; }
		public virtual bool IncludeSuitFeesForMassMail { get; set; }
        [CanBeNull]
        public virtual Address AlternateReturnAddress { get; set; }
        [CanBeNull]
        public virtual ClientSoftwareType ClientSoftware { get; set; }

		public virtual int NumberOfDaysToPostDateLetters { get; set; }
		public virtual bool TacLetterCopies { get; set; }
		public virtual bool CoverLetterToTac { get; set; }
		public virtual bool SendIntervenorPetition { get; set; }
		public virtual bool TacPetitionCopy { get; set; }
		public virtual bool IgnoreClientSuitCauseNumber { get; set; }
		public virtual bool IgnoreClientBankruptcyCodes { get; set; }

		public virtual int DisplayOrderNumber
		{
			get
			{
				if (_displayOrderNumber == 0)
				{
					_displayOrderNumber = 1;
				}

				return _displayOrderNumber;
			}
			set => _displayOrderNumber = value;
		}

        [NotNull]
		public override string Key
		{
			get => CreateKey(JurisdictionCode);
			set { }
		}
		public virtual bool IsTaxCollectionJurisdiction { get; set; }
		public virtual bool IsLitigationJurisdiction { get; set; }
		[TrimmedValueMaxLength(JurisdictionMap.LitigationClientNameMaxLength)]
        [CanBeNull]
        public virtual string LitigationClientName { get; set; }
        [CanBeNull]
        [TrimmedValueMaxLength(JurisdictionMap.LitigationOfficerNameMaxLength)]
		public virtual string LitigationOfficerName { get; set; }
		[TrimmedValueMaxLength(JurisdictionMap.AppraisalOfficerTitleMaxLength)]
        [CanBeNull]
        public virtual string AppraisalOfficerTitle { get; set; }
        [CanBeNull]
        public virtual CourtesyTitleType AppraisalOfficerCourtesyTitle { get; set; }
		[TrimmedValueMaxLength(JurisdictionMap.AppraisalOfficerNameMaxLength)]
        [CanBeNull]
        public virtual string AppraisalOfficerName { get; set; }
		[TrimmedValueMaxLength(JurisdictionMap.AppraisalOfficerSurnameMaxLength)]
        [CanBeNull]
        public virtual string AppraisalOfficerSurname { get; set; }
        [CanBeNull]
        [TrimmedValueMaxLength(JurisdictionMap.AppraisalLitigationContractDateMaxLength)]
		public virtual string AppraisalLitigationContractDate { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual JurisdictionEntityType EntityType { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(JurisdictionMap.LitigationARBNameMaxLength)]
        [CanBeNull]
        public virtual string LitigationARBName { get; set; }
		public virtual int? LitigationJudgmentVersion { get; set; }
		public virtual int? LitigationPropertyTableVersion { get; set; }
        [TrimmedValueMaxLength(JurisdictionMap.LitigationClientAcronymMaxLength)]
        [CanBeNull]
        public virtual string LitigationClientAcronym { get; set; }

        [CanBeNull]
        public virtual Address GetPaymentAddress()
		{
			return PaymentAddressType?.GetPaymentAddress(this);
		}

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value)
			where T : class, ICanHaveNaturalKeys, ICanSetJurisdiction
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.Jurisdiction = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.Jurisdiction = null);
		}

        [NotNull]
        public static string CreateKey([NotNull] string jurisdictionCode)
        {
            return jurisdictionCode;
        }
    }
}
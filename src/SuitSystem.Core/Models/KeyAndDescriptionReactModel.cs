using System;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Models.JSON;

using TexasCourtFiling.Domain.eFileTexas;

using TypeGen.Core.TypeAnnotations;

using Attorney = SuitSystem.Core.Domain.Attorney;
using SubjurisdictionModel = SuitSystem.Core.Service.SubjurisdictionModel;

namespace SuitSystem.Core.Models
{
    [ExportTsInterface, TsIgnoreBase]
    public class KeyAndDescriptionReactModel : IEquatable<KeyAndDescriptionReactModel>
    {
        public KeyAndDescriptionReactModel()
            : this("","")
        {
            // make json deserializer happy by adding a default constructor
        }

        public KeyAndDescriptionReactModel(SubjurisdictionModel subjurisdictionModel)
            : this(subjurisdictionModel.Key, subjurisdictionModel.ContractSortName)
        {
        }

        public KeyAndDescriptionReactModel(Claimant claimant)
            : this(claimant.Id.ToString(), claimant.Name)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] Subjurisdiction subjurisdiction)
            : this(subjurisdiction?.Key, subjurisdiction?.ContractSortName)
        {
        }

        public KeyAndDescriptionReactModel(AssetType assetType)
            : this(assetType.Key, assetType.Description)
        {
        }

        public KeyAndDescriptionReactModel(ChapterType chapterType)
            : this(chapterType.Key, chapterType.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] State state)
            :this(State.GetNonNullKey(state), State.GetNonNullDescription(state))
        {
        }

        public KeyAndDescriptionReactModel(BankruptcyStatusType bankruptcyStatusType)
            : this(bankruptcyStatusType.Key, bankruptcyStatusType.Description)
        {
        }

        public KeyAndDescriptionReactModel(KeyAndDescription keyAndDescription)
            : this(keyAndDescription.Key, keyAndDescription.Description)
        {
        }

        public KeyAndDescriptionReactModel(ListItem listItem)
            : this(listItem.Identifier, listItem.DisplayText)
        {
        }

        public KeyAndDescriptionReactModel(BankruptcyParticipantType participantType)
        : this(participantType.Key, participantType.Description)
        {
        }

        public KeyAndDescriptionReactModel(BankruptcyServiceType participantServiceType)
            : this(participantServiceType.Key, participantServiceType.Description)
        {
        }

        public KeyAndDescriptionReactModel(ClientNoticeStatusType clientNoticeStatusType)
            : this(clientNoticeStatusType.Key, clientNoticeStatusType.Description)
        {
        }

        public KeyAndDescriptionReactModel(DocumentType document)
            : this(document.Key, document.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] string key, [CanBeNull] string description)
        {
            Key = key ?? "";
            Description = description ?? "";
        }

        public KeyAndDescriptionReactModel(Jurisdiction jurisdiction)
            : this(jurisdiction.Key, jurisdiction.ContractSortName)
        {
        }

        public KeyAndDescriptionReactModel(AccountsOrTaxRecords accountsOrTaxRecords)
            : this(accountsOrTaxRecords.Key, accountsOrTaxRecords.Description)
        {
        }

        public KeyAndDescriptionReactModel(IncludeExcludeOnly includeExcludeOnly)
            : this(includeExcludeOnly.Key, includeExcludeOnly.Description)
        {
        }

        public KeyAndDescriptionReactModel(TaxYearFilterType taxYearFilterType)
            : this(taxYearFilterType.Key, taxYearFilterType.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] MustMustNotMay mustMustNotMay)
            : this(mustMustNotMay?.Key, mustMustNotMay?.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] Attorney attorney)
            : this(attorney?.Key, attorney?.Name)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] LegalAssistant legalAssistant)
            : this(legalAssistant?.Key, legalAssistant?.Name)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] Office office)
            : this(office?.Key, office?.Name)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] County county)
            : this(county?.Key, county?.Name)
        {
        }

        public KeyAndDescriptionReactModel(RequireExcludeNone requireExcludeNone)
            : this(requireExcludeNone.Key, requireExcludeNone.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] MassMailRunType massMailRunType)
            : this(massMailRunType?.Key, massMailRunType?.Description)
        {
        }

        public KeyAndDescriptionReactModel(PropertyAccountType propertyAccountType)
            : this(propertyAccountType.Key, propertyAccountType.Description)
        {
        }

        public KeyAndDescriptionReactModel(EventCategoryType eventCategoryType)
            : this(eventCategoryType.Key, eventCategoryType.Description)
        {
        }

        public KeyAndDescriptionReactModel(CourtesyTitleType courtesyTitleType)
            : this(courtesyTitleType?.Key, courtesyTitleType?.Description)
        {
        }

        public KeyAndDescriptionReactModel(ClerkType clerkType)
            : this(clerkType.Key, clerkType.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] User user, bool fillWithUnknown = true)
            : this(user?.Key??"unknown", user?.DisplayName??(fillWithUnknown ?"Unknown" :""))
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] Gender gender)
            : this(gender?.Key, gender?.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] BatchRow batchRow)
            : this(batchRow?.BatchId, batchRow?.Name)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] WorkingSet workingSet)
            : this(workingSet?.Id.ToString(), workingSet?.DisplayName)
        {
        }
        
        public KeyAndDescriptionReactModel(ScheduleDisplayType scheduleDisplayType)
            : this(scheduleDisplayType.Key, scheduleDisplayType.Description)
        {
        }

        public KeyAndDescriptionReactModel(DocumentCategory documentCategory)
            : this(documentCategory.Key, documentCategory.Description)
        {
        }

        public KeyAndDescriptionReactModel(Case @case)
            : this(@case.Id.ToString(), @case.GetCaseDetails())
        {
        }

        public KeyAndDescriptionReactModel(AssetTypeForSearch assetType)
            : this(assetType.Key, assetType.Description)
        {
        }

        public KeyAndDescriptionReactModel(BankruptcyPropertyAccount bankruptcyPropertyAccount)
            : this(bankruptcyPropertyAccount.Id.ToString(), bankruptcyPropertyAccount.AccountNumber)
        {
        }

        public KeyAndDescriptionReactModel(Hold hold)
            : this(hold.Key, hold.Name)
        {
        }

        public KeyAndDescriptionReactModel(BankruptcyCaseEventType bankruptcyCaseEventType)
            : this(bankruptcyCaseEventType.Key, bankruptcyCaseEventType.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] ContractStatus contractStatus)
            : this(contractStatus?.Key, contractStatus?.Description)
        {
        }

        public KeyAndDescriptionReactModel(ServicePartyType servicePartyType)
            : this(servicePartyType.Key, servicePartyType.Description)
        {
        }

        public KeyAndDescriptionReactModel(Country country)
            : this(country.Key, country.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] PaymentAccount paymentAccount)
            : this(paymentAccount?.Guid, paymentAccount?.AccountName)
        {
        }

        public KeyAndDescriptionReactModel(EFilingApi eFilingApi)
            : this(eFilingApi.Key, eFilingApi.Description)
        {
        }

        public KeyAndDescriptionReactModel(InterestCalcType interestCalcType)
            : this(interestCalcType.Key, interestCalcType.Description)
        {
        }

        public KeyAndDescriptionReactModel(OfficeType officeType)
            : this(officeType.Key, officeType.Description)
        {
        }

        public KeyAndDescriptionReactModel(LawOfficerType lawOfficerType)
            : this(lawOfficerType.Key, lawOfficerType.Description)
        {
        }

        public KeyAndDescriptionReactModel(ServiceOfficer serviceOfficer)
            : this(serviceOfficer.Key, serviceOfficer.Description)
        {
        }

        public KeyAndDescriptionReactModel(SuitDefendantType suitDefendantType)
            : this(suitDefendantType.Key, suitDefendantType.Description)
        {
        }

        public KeyAndDescriptionReactModel(Capacity capacity)
            : this(capacity.Key, capacity.Description)
        {
        }

        public KeyAndDescriptionReactModel(BusinessStatus businessStatus)
            : this(businessStatus.Key, businessStatus.Description)
        {
        }

        public KeyAndDescriptionReactModel(ServiceType serviceType)
            : this(serviceType.Key, serviceType.Description)
        {
        }

        public KeyAndDescriptionReactModel(CommonServiceParty commonServiceParty)
            : this(commonServiceParty.Id.ToString(), commonServiceParty.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] SecretaryOfStateType secretaryOfStateType)
            : this(secretaryOfStateType?.Key, secretaryOfStateType?.Description)
        {
        }

        public KeyAndDescriptionReactModel(JurisdictionBTotalsBucketPriority jurisdictionBTotalsBucketPriority)
            : this(jurisdictionBTotalsBucketPriority.BTotalsBucketType.Key, jurisdictionBTotalsBucketPriority.BTotalsBucketType.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] ClientSoftwareType clientSoftwareType)
            : this(clientSoftwareType?.Key, clientSoftwareType?.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] BaseTaxType baseTaxType)
            : this(baseTaxType?.Key, baseTaxType?.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] PaymentAddressType paymentAddressType)
            : this(paymentAddressType?.Key, paymentAddressType?.Description)
        {
        }

        public KeyAndDescriptionReactModel([CanBeNull] TaxCalcRoundingType taxCalcRoundingType)
            : this(taxCalcRoundingType?.Key, taxCalcRoundingType?.Key)
        {
        }

        public KeyAndDescriptionReactModel(JurisdictionEntityType jurisdictionEntityType)
            : this(jurisdictionEntityType.Key, jurisdictionEntityType.Description)
        {
        }

        public KeyAndDescriptionReactModel(BTotalsBucketType bTotalsBucketType)
            : this(bTotalsBucketType.Key, bTotalsBucketType.Description)
        {
        }

        [TsNotNull, NotNull]
        public string Key { get; set; }
        [TsNotNull, NotNull]
        public string Description { get; set; }

        public bool Equals(KeyAndDescriptionReactModel other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return Key == other.Key && Description == other.Description;
        }

        public override bool Equals(object obj)
        {
            if (obj is null)
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj.GetType() != GetType())
            {
                return false;
            }

            return Equals((KeyAndDescriptionReactModel)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Key, Description);
        }

        public override string ToString()
        {
            throw new InvalidOperationException("Use Key and/or Description, not implicit conversion of KeyAndDescriptionReactModel to string");
        }
    }
}
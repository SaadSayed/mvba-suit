using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Comparers;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service
{
    public interface IDropDownListValueService
    {
        IOrderedEnumerable<Attorney> GetActiveAttorneysAndCaseAttorneyOrderedByName(Attorney signingAttorney);
        IOrderedEnumerable<LawOfficer> GetActiveLawOfficersInCountyAndCaseLawOfficerOrderedByName([NotNull] County county, LawOfficer saleOfficer);
        IOrderedEnumerable<BankruptcyStatusType> GetBankruptcyStatusTypesOrderedByDisplayOrderNumber();
        IOrderedEnumerable<JurisdictionBTotalsBucketPriority> GetBTotalPrioritiesForJurisdictionOrderedByDisplayOrderNumber(Jurisdiction jurisdiction);
        IOrderedEnumerable<BusinessStatus> GetBusinessStatusesOrderedByDescription();
        IOrderedEnumerable<SuitCaseStatusType> GetSuitCaseStatusTypesOrderedByDisplayOrderNumber();
        IOrderedEnumerable<CommonServicePartyForDropDownList> GetCommonServicePartiesOrderedByDescription();
        IOrderedEnumerable<County> GetFilingCountiesForAllActiveTaxCollectionJurisdictionsOrderedByName();
        IOrderedEnumerable<County> GetCountiesThatHaveCourtsOrderedByName();
        IOrderedEnumerable<DamageAmountType> GetDamageAmountTypesOrderedByDisplayOrderNumber();
        IOrderedEnumerable<TractTaxRecord> GetMobileHomeTaxRecords(Tract tract);
        IOrderedEnumerable<PropertyAccountType> GetPropertyAccountTypesOrderedByDisplayOrderNumber();
        IOrderedEnumerable<SecretaryOfStateType> GetSecretaryOfStateTypesOrderedByDisplayOrderNumber();
        IOrderedEnumerable<StateCourtForDropDownList> GetStateCourtsForDropDownListOrderedByCourtNumber(bool showZeroDistrictCourt = false);
        IEnumerable<RavenWorkOrder> GetWorkOrders();
        IOrderedEnumerable<RavenLetterTemplate> GetLetterTemplatesOrderedByActiveThenByDisplayOrderNumber();
    }

    [UsedImplicitly]
    public class DropDownListValueService : IDropDownListValueService
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public DropDownListValueService(
            IRepository repository,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _repository = repository;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        public IOrderedEnumerable<PropertyAccountType> GetPropertyAccountTypesOrderedByDisplayOrderNumber()
        {
            return PropertyAccountType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber);
        }

        public IOrderedEnumerable<BankruptcyStatusType> GetBankruptcyStatusTypesOrderedByDisplayOrderNumber()
        {
            return BankruptcyStatusType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber);
        }

        public IOrderedEnumerable<RavenLetterTemplate> GetLetterTemplatesOrderedByActiveThenByDisplayOrderNumber()
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                return session.Query<RavenLetterTemplate>().ToList()
                    .OrderBy(x => !x.Active)
                    .ThenBy(x => x.DisplayOrderNumber);
            }
        }

        public IOrderedEnumerable<Attorney> GetActiveAttorneysAndCaseAttorneyOrderedByName(Attorney signingAttorney)
        {
            return _repository.GetAll(new GetActiveAttorneysAndCaseAttorneyQuery(signingAttorney))
                .OrderBy(x => x.Name);
        }

        public IOrderedEnumerable<SuitCaseStatusType> GetSuitCaseStatusTypesOrderedByDisplayOrderNumber()
        {
            return SuitCaseStatusType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber);
        }

        public IOrderedEnumerable<StateCourtForDropDownList> GetStateCourtsForDropDownListOrderedByCourtNumber(bool showZeroDistrictCourt = false)
        {
            var stateCourtsOrderedByCourtNumber = _mediator.GetAllStateCourtsForDropDownList(showZeroDistrictCourt);
            return stateCourtsOrderedByCourtNumber
                .OrderBy(x => x.CourtNumber, new OrdinalNumberComparer());
        }

        public IOrderedEnumerable<County> GetFilingCountiesForAllActiveTaxCollectionJurisdictionsOrderedByName()
        {
            var countiesForAllActiveJurisdictions = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName.Request()).Result
                .SelectMany(x => x.FilingCounties)
                .Distinct()
                .OrderBy(x => x.Name);
            return countiesForAllActiveJurisdictions;
        }

        public IOrderedEnumerable<BusinessStatus> GetBusinessStatusesOrderedByDescription()
        {
            return BusinessStatus.GetAll()
                .OrderBy(x => x.Description);
        }

        public IOrderedEnumerable<SecretaryOfStateType> GetSecretaryOfStateTypesOrderedByDisplayOrderNumber()
        {
            return SecretaryOfStateType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber);
        }

        public IOrderedEnumerable<CommonServicePartyForDropDownList> GetCommonServicePartiesOrderedByDescription()
        {
            return _mediator.GetAllCommonServicePartiesForDropDownList()
                .OrderBy(x => x.Description);
        }

        public IOrderedEnumerable<LawOfficer> GetActiveLawOfficersInCountyAndCaseLawOfficerOrderedByName(County county, LawOfficer saleOfficer)
        {
            return _repository.GetAll(new GetLawOfficersByCountyQuery(county))
                .WhereActiveOrInUse(saleOfficer)
                .OrderBy(x => x.Name);
        }

        public IOrderedEnumerable<County> GetCountiesThatHaveCourtsOrderedByName()
        {
            return _mediator.GetAllStateCourts()
                .SelectMany(x => x.Counties)
                .Distinct()
                .OrderBy(county => county.Name);
        }

        public IOrderedEnumerable<DamageAmountType> GetDamageAmountTypesOrderedByDisplayOrderNumber()
        {
            return DamageAmountType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber);
        }

        public IOrderedEnumerable<JurisdictionBTotalsBucketPriority> GetBTotalPrioritiesForJurisdictionOrderedByDisplayOrderNumber(Jurisdiction jurisdiction)
        {
            var jurisdictionBTotalsBucketPriorities = jurisdiction.BTotalPriorities;
            if (jurisdictionBTotalsBucketPriorities.Count == 0)
            {
                jurisdictionBTotalsBucketPriorities = BTotalsBucketType.GetAll()
                    .OrderBy(x => x.DefaultPriority)
                    .Select((x, i) => GetJurisdictionBTotalsBucketPriority(jurisdiction, x, i))
                    .ToList();
            }

            return jurisdictionBTotalsBucketPriorities
                .OrderBy(x => x.DisplayOrderNumber);
        }

        public static JurisdictionBTotalsBucketPriority GetJurisdictionBTotalsBucketPriority(Jurisdiction jurisdiction, BTotalsBucketType bTotalsBucketType, int i)
        {
            return new JurisdictionBTotalsBucketPriority
            {
                BTotalsBucketType = bTotalsBucketType,
                DisplayOrderNumber = i,
                Jurisdiction = jurisdiction
            };
        }

        public IOrderedEnumerable<TractTaxRecord> GetMobileHomeTaxRecords(Tract tract)
        {
            return tract.TractPropertyAccounts
                .SelectMany(y => y.TractTaxRecords)
                .Where(y => y.IsMobileHome)
                .OrderBy(x => x.TaxYear)
                .ThenBy(x => x.Subjurisdiction.DisplayOrderNumber);
        }

        public IEnumerable<RavenWorkOrder> GetWorkOrders()
        {
            List<RavenWorkOrder> workOrders;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session
                    .Query<RavenWorkOrder, WorkOrderStatusIndex>()
                    .Where(x => x.JurisdictionCode != null); // *** do not replace != with is check here
                workOrders = session.GetAllFrom(query).ToList();
            }

            return workOrders;
        }

        public static List<RavenWorkOrder> ExcludeWorkOrdersMissingLetterDate(IEnumerable<RavenWorkOrder> enterpriseWorkOrders)
        {
            var workOrders = enterpriseWorkOrders.Where(x => x.LetterDate.HasValue).ToList();
            return workOrders;
        }
    }
}
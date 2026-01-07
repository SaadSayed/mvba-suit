using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.SubstantialList;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class BuildSubstantialListAccountQuery : RequestHandler<BuildSubstantialListAccountQuery.Request, IRavenQueryable<PropertyAccountRow>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public BuildSubstantialListAccountQuery(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IRavenQueryable<PropertyAccountRow> Build(DocumentSessionQueryWrapper querySession, SubstantialListQueryModel queryModel)
        {
            var query = _ravenDbRepository.Query<PropertyAccountRow, PropertyAccountIndex>(querySession);
            if (!(queryModel.Jurisdiction is null))
            {
                query = query.Where(x => x.JurisdictionKey == queryModel.Jurisdiction.Key);
            }
            else if (queryModel.Jurisdictions?.Any() == true)
            {
                query = query.Where(x => x.JurisdictionKey.In(queryModel.Jurisdictions));
            }

            query = query.QueryOnName(queryModel);
            query = query.QueryOnAccountNumber(queryModel);
            query = query.QueryOnGeoNumber(queryModel);
            query = query.QueryOnOwnerId(queryModel);

            query = query.QueryOnCurrentNextWorkableTotalDue(queryModel);
            query = query.QueryOnCurrentNextTotalDue(queryModel);
            query = query.QueryOnCurrentNextDelinquentTaxes(queryModel);

            query = query.QueryOnCurrentNextWorkableTotalDueBySubjurisdiction(queryModel);
            query = query.QueryOnCurrentNextTotalDueBySubjurisdiction(queryModel);
            query = query.QueryOnCurrentNextDelinquentTaxesBySubjurisdiction(queryModel);
            query = query.QueryOnSelectedSubjurisdictions(queryModel);
            query = query.QueryOnAmountTypeRange(queryModel);
            query = query.QueryOnTaxYearRange(queryModel);

            query = query.FilterOnSelectedSubjurisdiction(queryModel);
            query = query.QueryOnExcludeOrOnlySuits(queryModel);
            query = query.QueryOnExcludeOrOnlyBankruptcies(queryModel);
            query = query.QueryOnExcludeOrOnlyJudgments(queryModel);
            query = query.QueryOnExcludeOrOnlyReturns(queryModel);
            query = query.QueryOnValidNames(queryModel);
            query = query.QueryOnExcludeOrOnlyQuarterPayCurrentYearAccounts(queryModel);

            query = query.QueryOnMustOweIn(queryModel);
            query = query.QueryOnCannotOweIn(queryModel);
            query = query.QueryMustOweTaxesBefore(queryModel);
            query = query.QueryOnCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnCannotOweAnyTaxesAfter(queryModel);
            query = query.QueryOnMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnRealPropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnRealPropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnPersonalPropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnPersonalPropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnOilPropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnOilPropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnMobileHomePropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnMobileHomePropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnOtherPropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnOtherPropertyTypeCannotOweAnyTaxesBefore(queryModel);
            query = query.QueryOnUnknownPropertyTypeMostRecentTaxesMustBeAfter(queryModel);
            query = query.QueryOnUnknownPropertyTypeCannotOweAnyTaxesBefore(queryModel);

            query = query.FilterOnSelectedPropertyType(queryModel);
            query = query.QueryOnSelectedPropertyTypes(queryModel);

            query = query.QueryOnExcludedHolds(queryModel);
            query = query.QueryOnRequiredHolds(queryModel);
            query = query.FilterOnSelectedHold(queryModel);

            query = query.OrderInRaven(queryModel);

            return query;
        }

        protected override IRavenQueryable<PropertyAccountRow> Handle(Request request)
        {
            return Build(request.SessionQuery, request.QueryModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IRavenQueryable<PropertyAccountRow>>
        {
            public Request(DocumentSessionQueryWrapper querySession, SubstantialListQueryModel queryModel)
            {
                SessionQuery = querySession;
                QueryModel = queryModel;
            }

            public DocumentSessionQueryWrapper SessionQuery { get; }
            public SubstantialListQueryModel QueryModel { get; }
        }
    }
}
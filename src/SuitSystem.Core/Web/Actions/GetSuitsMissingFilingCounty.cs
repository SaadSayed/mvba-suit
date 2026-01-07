using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetSuitsMissingFilingCounty : RequestHandler<GetSuitsMissingFilingCounty.Request, SuitCaseSearchResultsModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitsMissingFilingCounty(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private SuitCaseSearchResultsModel Get()
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<RavenSuitCase, SuitCaseSearchIndex>()
                    .Where(x => x.FilingCountyId == 0 && x.CauseNumber != null); // *** do not replace != with is check here
                var cases = session.GetAllFrom(query, uint.MaxValue).ToList();
                _mediator.Send(new RemoveDeletedCasesFromRavenAndList.Request(cases)).Wait();
                var records = cases
                    .Where(x => !(x.CauseNumber is null))
                    .Select(GetSuitCaseListing)
                    .ToList();

                var caseSearchResultsModel = new SuitCaseSearchResultsModel
                {
                    TotalCount = records.Count,
                    ReturnResultsMessage = $"Search returned {records.Count} results",
                    List = records
                };
                if (records.Count == 0)
                {
                    caseSearchResultsModel.Alert = Alert.Success("No suits with missing county found.");
                }

                return caseSearchResultsModel;
            }
        }

        private static SuitCaseListing GetSuitCaseListing(RavenSuitCase x)
        {
            return new SuitCaseListing
            {
                Id = x.CaseId,
                ControlNumber = x.ControlNumber,
                CauseNumber = x.CauseNumber,
                CreateDate = x.CreateDate.ConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976(),
                DateFiled = x.DateFiled.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976(),
                PlaintiffStyling = x.PlaintiffStyling,
                DefendantStyling = x.DefendantStyling,
                SuitType = x.SuitType,
                Inactive = x.Inactive
            };
        }

        protected override SuitCaseSearchResultsModel Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseSearchResultsModel>
        {
        }
    }
}
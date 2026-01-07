using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetMassMailingStatisticsDataDependentFiltersAngular : RequestHandler<GetMassMailingStatisticsDataDependentFiltersAngular.Request, MassMailingStatisticsPageModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetMassMailingStatisticsDataDependentFiltersAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private MassMailingStatisticsPageModel GetFilters(MassMailingStatisticsRequestComponentModel request)
        {
            var workOrders = _mediator.Send(new GetMatchingWorkOrdersForMassMailStatistics.Request(request)).Result.ToList();
            var requestingUserLoginNameToCount = workOrders
                .Select(x => x.RequestingUserLoginName)
                .GroupBy(x => x)
                .ToDictionary(x => x.Key, x => x.Count());
            var operatingUserLoginNameToCount = workOrders
                .SelectMany(x => x.Events)
                .Select(x => x.AlteringUserLoginName)
                .GroupBy(x => x)
                .ToDictionary(x => x.Key, x => x.Count());
            var letterTemplates = workOrders
                .Select(x => x.LetterTemplate)
                .GroupBy(x => x)
                .Select(x => new KeyValue(x.Key, WriteMassMailReportOptionsFile.GetTemplateName(x.Key) + " (" + x.Count() + ")"))
                .ToList();
            var users = _mediator.Send(new GetAllUsersResolveAliases.Request()).Result.ToList();
            var requesters = users.Where(x => requestingUserLoginNameToCount.ContainsKey(x.LoginName))
                .Select(x => new KeyValue(x.Id, x.DisplayName + " (" + requestingUserLoginNameToCount[x.LoginName] + ")"))
                .ToList();
            var operators = users.Where(x => operatingUserLoginNameToCount.ContainsKey(x.LoginName))
                .Select(x => new KeyValue(x.Id, x.DisplayName + " (" + operatingUserLoginNameToCount[x.LoginName] + ")"))
                .ToList();
            return new MassMailingStatisticsPageModel
            {
                LetterTemplates = new DropDownListModel
                {
                    Values = letterTemplates
                },
                Requesters = new DropDownListModel
                {
                    Values = requesters
                },
                Operators = new DropDownListModel
                {
                    Values = operators
                }
            };
        }

        protected override MassMailingStatisticsPageModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new MassMailingStatisticsPageModel
                {
                    Alert = alert
                };
            }

            if (!request.RequestModel.IsValidRequestComponent(out var componentAlert))
            {
                return new MassMailingStatisticsPageModel
                {
                    Alert = componentAlert
                };
            }
            return GetFilters(request.RequestModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MassMailingStatisticsPageModel>
        {
            public Request(MassMailingStatisticsRequestComponentModel requestModel)
            {
                RequestModel = requestModel;
            }

            [TsNotNull, NotNull]
            public MassMailingStatisticsRequestComponentModel RequestModel { get; }
        }
    }
}
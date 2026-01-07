using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GenerateAllBankruptcyCasesCsvFileReact : RequestHandler<GenerateAllBankruptcyCasesCsvFileReact.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAllBankruptcyCasesCsvFileReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Generate(Request request)
        {
            var (cases, _) = _mediator.Send(new SearchRavenForBankruptcyCasesByKeywordOrderedByCreateDateDescending.Request(request.Query, 0, int.MaxValue)).Result;

            if (!cases.Any())
            {
                return new RouteInfo
                {
                    Alert = Alert.Failure("Error generating export - no matching Cases")
                };
            }

            var alert = _mediator.Send(new GenerateBankruptcyCasesCsv.Request(cases)).Result;
            if (!alert.IsSuccess())
            {
                return new RouteInfo
                {
                    Alert = alert
                };
            }

            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(DownloadAdvancedBankruptcyCaseSearchCsvFileAngular.SessionKey, "Bankruptcy Case Search Export")).Result;
        }

        protected override RouteInfo Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new RouteInfo
                {
                    Alert = alert
                };
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Query { get; set; } = "";
        }
    }
}
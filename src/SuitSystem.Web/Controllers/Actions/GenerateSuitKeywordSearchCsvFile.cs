using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions
{
    [UsedImplicitly]
    public sealed class GenerateSuitKeywordSearchCsvFile : RequestHandler<GenerateSuitKeywordSearchCsvFile.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSuitKeywordSearchCsvFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(string query)
        {
            var (cases, _) = _mediator.Send(new SearchRavenForSuitCasesByKeywordOrderedByCreateDateDescending.Request(query, 0, 10000)).Result;

            {
                _mediator.Send(new RemoveDeletedCasesFromRavenAndList.Request(cases)).Wait();
                return _mediator.Send(new GenerateAdvancedCaseSearchLinePerCaseCsvFile.Request(cases, true)).Result;
            }
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request.Query);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public string Query { get; set; } = "";
        }
    }
}
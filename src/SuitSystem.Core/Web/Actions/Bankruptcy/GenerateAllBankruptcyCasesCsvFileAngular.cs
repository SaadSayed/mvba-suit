using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GenerateAllBankruptcyCasesCsvFileAngular : RequestHandler<GenerateAllBankruptcyCasesCsvFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAllBankruptcyCasesCsvFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(Request request)
        {
            var (cases, _) = _mediator.Send(new SearchRavenForBankruptcyCasesByKeywordOrderedByCreateDateDescending.Request(request.Query, 0, int.MaxValue)).Result;

            if (!cases.Any())
            {
                return Alert.Failure("Error generating export - no matching Cases");
            }

            return _mediator.Send(new GenerateBankruptcyCasesCsv.Request(cases)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public string Query { get; set; } = "";
        }
    }
}
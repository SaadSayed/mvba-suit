using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SetupBankruptcyAttorneyAngular : RequestHandler<SetupBankruptcyAttorneyAngular.Request, BankruptcyAttorneyAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupBankruptcyAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyAttorneyAngularModel New(BankruptcyCase bankruptcyCase)
        {
            var bankruptcyAttorneyModel = _mediator.Send(new ConvertToBankruptcyAttorneyAngularModel.Request(bankruptcyCase)).Result;
            return bankruptcyAttorneyModel;
        }

        protected override BankruptcyAttorneyAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyAttorneyAngularModel
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return New(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyAttorneyAngularModel>
        {
            public Request(string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}
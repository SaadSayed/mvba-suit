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
    public sealed class GetBankruptcyAttorneyAngular : RequestHandler<GetBankruptcyAttorneyAngular.Request, BankruptcyAttorneyAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyAttorneyAngularModel Edit(BankruptcyAttorney bankruptcyAttorney)
        {
            var model = _mediator.Send(new ConvertToBankruptcyAttorneyAngularModel.Request(bankruptcyAttorney)).Result;
            return model;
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

            var bankruptcyAttorney = _mediator.GetBankruptcyAttorney(request.BankruptcyAttorneyId); // checked

            return Edit(bankruptcyAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyAttorneyAngularModel>
        {
            public Request(string bankruptcyAttorneyId)
            {
                BankruptcyAttorneyId = bankruptcyAttorneyId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyAttorney))]
            public string BankruptcyAttorneyId { get; }
        }
    }
}
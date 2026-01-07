using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyTractAngular : RequestHandler<GetBankruptcyTractAngular.Request, BankruptcyTractAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyTractAngularModel Edit(BankruptcyTract bankruptcyTract)
        {
            var model = _mediator.Send(new ConvertToBankruptcyCaseTractAngularModel.Request(bankruptcyTract)).Result;
            return model;
        }

        protected override BankruptcyTractAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyTractAngularModel
                {
                    Alert = alert
                };
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.BankruptcyTractId); // checked

            return Edit(bankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTractAngularModel>
        {
            public Request(string bankruptcyTractId)
            {
                BankruptcyTractId = bankruptcyTractId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string BankruptcyTractId { get; }
        }
    }
}
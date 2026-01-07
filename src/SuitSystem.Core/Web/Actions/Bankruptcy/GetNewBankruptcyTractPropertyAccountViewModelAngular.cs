using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetNewBankruptcyTractPropertyAccountViewModelAngular : RequestHandler<GetNewBankruptcyTractPropertyAccountViewModelAngular.Request, BankruptcyPropertyAccountAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetNewBankruptcyTractPropertyAccountViewModelAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override BankruptcyPropertyAccountAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyPropertyAccountAngularModel
                {
                    Alert = alert
                };
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.BankruptcyTractId); // checked

            var user = _mediator.Send(new GetCurrentUser.Request()).Result;
            return _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(bankruptcyTract, user)).Result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccountAngularModel>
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
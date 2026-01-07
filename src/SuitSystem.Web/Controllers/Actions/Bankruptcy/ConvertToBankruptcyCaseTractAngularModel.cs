using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

namespace SuitSystem.Web.Controllers.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyCaseTractAngularModel : RequestHandler<ConvertToBankruptcyCaseTractAngularModel.Request, BankruptcyTractAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyCaseTractAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyTractAngularModel Convert(BankruptcyTract bankruptcyTract)
        {
            var result = _mediator.Send(new ConvertToBankruptcyCaseTractModel2.Request(bankruptcyTract)).Result;
            var model = result.MapTo<BankruptcyTractAngularModel>();
            model.Id = result.Id.ToString();
            return model;
        }

        protected override BankruptcyTractAngularModel Handle(Request request)
        {
            return Convert(request.BankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTractAngularModel>
        {
            public Request(BankruptcyTract bankruptcyTract)
            {
                BankruptcyTract = bankruptcyTract;
            }

            public BankruptcyTract BankruptcyTract { get; }
        }
    }
}
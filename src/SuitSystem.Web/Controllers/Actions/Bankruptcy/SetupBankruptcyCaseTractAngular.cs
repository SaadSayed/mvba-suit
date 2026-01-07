using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SetupBankruptcyCaseTractAngular : RequestHandler<SetupBankruptcyCaseTractAngular.Request, BankruptcyTractAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupBankruptcyCaseTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private BankruptcyTractAngularModel Setup(BankruptcyCase bankruptcyCase)
        {
            var result = _mediator.Send(new SetupBankruptcyCaseTractModel2.Request(bankruptcyCase.Id)).Result;
            var model = result.MapTo<BankruptcyTractAngularModel>();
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

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked

            return Setup(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTractAngularModel>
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
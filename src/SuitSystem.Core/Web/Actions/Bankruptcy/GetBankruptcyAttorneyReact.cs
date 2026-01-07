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
    public sealed class GetBankruptcyAttorneyReact : RequestHandler<GetBankruptcyAttorneyReact.Request, ReactResponseModel<BankruptcyAttorneyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyAttorneyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyAttorneyReactModel> Edit(BankruptcyAttorney bankruptcyAttorney)
        {
            var model = _mediator.Send(new ConvertToBankruptcyAttorneyReactModel.Request(bankruptcyAttorney)).Result;
            return new ReactResponseModel<BankruptcyAttorneyReactModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<BankruptcyAttorneyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyAttorneyReactModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyAttorney = _mediator.GetBankruptcyAttorney(request.BankruptcyAttorneyId); // checked

            return Edit(bankruptcyAttorney);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyAttorneyReactModel>>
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
using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyTractReact : RequestHandler<GetBankruptcyTractReact.Request, ReactResponseModel<BankruptcyTractReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyTractReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyTractReactModel> Edit(BankruptcyTract bankruptcyTract)
        {
            var model = _mediator.Send(new ConvertToBankruptcyTractReactModel.Request(bankruptcyTract)).Result;
            return new ReactResponseModel<BankruptcyTractReactModel>(model, Alert.Empty());
        }

        protected override ReactResponseModel<BankruptcyTractReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyTractReactModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.BankruptcyTractId); // checked

            return Edit(bankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyTractReactModel>>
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
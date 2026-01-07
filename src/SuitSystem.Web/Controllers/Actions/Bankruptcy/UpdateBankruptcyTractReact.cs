using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyTractReact : RequestHandler<UpdateBankruptcyTractReact.Request, ReactResponseModel<BankruptcyTractReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyTractReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyTractReactModel> Update(BankruptcyTract bankruptcyTract, Request request)
        {
            var result = _mediator.Send(new UpdateBankruptcyTract.Request(
                bankruptcyTract,
                request.AccountNumber,
                request.AssessedName,
                request.PropertyDescription,
                request.SitusAddress,
                request.DisplayOrderNumber,
                request.PropertyTypeKey)).Result;
            if (!result.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyTractReactModel>
                {
                    Alert = result
                };
            }

            var model = _mediator.Send(new ConvertToBankruptcyTractReactModel.Request(bankruptcyTract)).Result;
            return new ReactResponseModel<BankruptcyTractReactModel>(model, result);
        }

        protected override ReactResponseModel<BankruptcyTractReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyTractReactModel>(null, alert);
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.Id); // checked

            return Update(bankruptcyTract, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyTractReactModel>>, IHavePopulateBankruptcyTractFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNotNull]
            public string PropertyTypeKey { get; set; } = "";
            [TsNull]
            public string AssessedName { get; set; }
            [TsNull]
            public string PropertyDescription { get; set; }
            [TsNull]
            public RequestUsAddressModel SitusAddress { get; set; }
            public int DisplayOrderNumber { get; set; }
        }
    }
}
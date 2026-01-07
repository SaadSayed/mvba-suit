using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Web.Controllers.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyTractAngular : RequestHandler<UpdateBankruptcyTractAngular.Request, AngularResponseModel<BankruptcyTractAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyTractAngularModel> Update(BankruptcyTract bankruptcyTract, IHavePopulateBankruptcyTractFieldsAngular request)
        {
            var situsAddressModel = request.SitusAddress is null
                ? null
                : new RequestUsAddressModel
                {
                    CareOf = request.SitusAddress.CareOf,
                    Street = request.SitusAddress.Street,
                    City = request.SitusAddress.City,
                    StateKey = request.SitusAddress.State?.SelectedValue?.Key,
                    ZipCode = request.SitusAddress.ZipCode,
                    ZipPlus = request.SitusAddress.ZipPlus
                };
            var result = _mediator.Send(new UpdateBankruptcyTract.Request(
                bankruptcyTract,
                request.AccountNumber,
                request.AssessedName,
                request.LegalDescription,
                situsAddressModel,
                request.DisplayOrderNumber,
                request.PropertyType?.SelectedValue?.Key)).Result;
            if (!result.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyTractAngularModel>
                {
                    Alert = result
                };
            }

            var model = _mediator.Send(new ConvertToBankruptcyCaseTractAngularModel.Request(bankruptcyTract)).Result;
            return new AngularResponseModel<BankruptcyTractAngularModel>(model, result);
        }

        protected override AngularResponseModel<BankruptcyTractAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyTractAngularModel>(null, alert);
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.Id); // checked

            return Update(bankruptcyTract, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyTractAngularModel>>, IHavePopulateBankruptcyTractFieldsAngular
        {
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNull]
            public string AssessedName { get; set; }
            [TsNull]
            public string LegalDescription { get; set; }
            [TsNull]
            public AddressRequestModel SitusAddress { get; set; }
            public int DisplayOrderNumber { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey PropertyType { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string Id { get; set; } = "";
        }
    }
}
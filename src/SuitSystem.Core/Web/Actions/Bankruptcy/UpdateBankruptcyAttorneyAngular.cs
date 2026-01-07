using System.Collections.Generic;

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
    public sealed class UpdateBankruptcyAttorneyAngular : RequestHandler<UpdateBankruptcyAttorneyAngular.Request, AngularResponseModel<BankruptcyAttorneyAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyAttorneyAngularModel> Save(BankruptcyAttorney bankruptcyAttorney, IHavePopulateBankruptcyAttorneyFieldsAngular request)
        {
            var populateAlert = _mediator.Send(new PopulateBankruptcyAttorneyAngular.Request(request, bankruptcyAttorney)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyAttorneyAngularModel>(null, populateAlert);
            }

            var alert = _mediator.SaveToSqlServer(bankruptcyAttorney);
            if (alert.IsSuccess())
            {
                // have to do this because the link from attorney to represented parties is inverse
                foreach (var participant in bankruptcyAttorney.RepresentedParties)
                {
                    _mediator.SaveToSqlServer(participant);
                }
            }
            var model = _mediator.Send(new ConvertToBankruptcyAttorneyAngularModel.Request(bankruptcyAttorney)).Result;
            alert = alert.ToAlert("Bankruptcy Attorney was successfully updated.");
            return new AngularResponseModel<BankruptcyAttorneyAngularModel>(model, alert);
        }

        protected override AngularResponseModel<BankruptcyAttorneyAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyAttorneyAngularModel>(null, alert);
            }

            var bankruptcyAttorney = _mediator.GetBankruptcyAttorney(request.Id); // checked

            return Save(bankruptcyAttorney, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyAttorneyAngularModel>>, IHavePopulateBankruptcyAttorneyFieldsAngular
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyAttorney))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string FirmName { get; set; }
            [TsNull]
            public string Email { get; set; }
            [TsNull]
            public AngularPhoneModel Phone { get; set; }
            [TsNull]
            public AngularPhoneModel Fax { get; set; }
            [TsNull]
            public AddressRequestModel Address { get; set; }
            [TsNull]
            public string ServiceTypeKey { get; set; }
            [TsNull]
            public string StatusKey { get; set; }
            [TsNull]
            public IList<SelectedValueWithIdAndSelected> Participants { get; set; }
        }
    }
}
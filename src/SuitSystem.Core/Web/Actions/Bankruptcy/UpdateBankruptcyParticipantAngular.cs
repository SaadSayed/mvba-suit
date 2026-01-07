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
    public sealed class UpdateBankruptcyParticipantAngular : RequestHandler<UpdateBankruptcyParticipantAngular.Request, AngularResponseModel<BankruptcyParticipantAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyParticipantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyParticipantAngularModel> Update(Participant participant, IHavePopulateParticipantFieldsAngular request)
        {
            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseParticipantAngular.Request(participant, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyParticipantAngularModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(participant);
            var model = _mediator.Send(new ConvertToBankruptcyParticipantAngularModel.Request(participant)).Result;
            var alert = notification.ToAlert($"{participant.ParticipantType.Description} was successfully updated.");
            return new AngularResponseModel<BankruptcyParticipantAngularModel>(model, alert);
        }

        protected override AngularResponseModel<BankruptcyParticipantAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyParticipantAngularModel>(null, alert);
            }

            var participant = _mediator.GetParticipant(request.Id); // checked

            return Update(participant, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyParticipantAngularModel>>, IHavePopulateParticipantFieldsAngular
        {
            [TsNotNull, NotNull, ValidationType(typeof(Participant))]
            public string Id { get; set; } = "";
            [TsNull]
            public string CustomParticipantType { get; set; }
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string SSN { get; set; }
            [TsNull]
            public string CorporateTaxId { get; set; }
            [TsNull]
            public string Email { get; set; }
            [TsNull]
            public string AKAs { get; set; }
            [TsNull]
            public string FKAs { get; set; }
            public bool IsProSe { get; set; }
            [TsNull]
            public AddressRequestModel Address { get; set; } = new AddressRequestModel();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ParticipantType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey ServiceType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public IList<SelectedValueWithIdAndSelected> Attorneys { get; set; } = new List<SelectedValueWithIdAndSelected>();
            [TsNull]
            public AngularPhoneModel Fax { get; set; } = new AngularPhoneModel();
            [TsNull]
            public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
            [TsNotNull]
            public ParticipantRules Rules { get; set; } = new ParticipantRules();
        }
    }
}
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyParticipantAngular : RequestHandler<CreateBankruptcyParticipantAngular.Request, AngularResponseModel<BankruptcyParticipantAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyParticipantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyParticipantAngularModel> Save(BankruptcyCase bankruptcyCase, IHavePopulateParticipantFieldsAngular request)
        {
            var participant = new Participant
            {
                BankruptcyCase = bankruptcyCase
            };

            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseParticipantAngular.Request(participant, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyParticipantAngularModel>(null, populateAlert);
            }

            participant.BankruptcyCase.Participants.Add(participant);

            var notification = _mediator.SaveToSqlServer(participant);
            var alert = notification.ToAlert($"{participant.ParticipantType.Description} was successfully saved.");
            var model = _mediator.Send(new ConvertToBankruptcyParticipantAngularModel.Request(participant)).Result;
            return new AngularResponseModel<BankruptcyParticipantAngularModel>(model, alert);
        }

        protected override AngularResponseModel<BankruptcyParticipantAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyParticipantAngularModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            if (!(request.ParticipantType.SelectedValue?.Key is null))
            {
                var type = BankruptcyParticipantType.GetFor(request.ParticipantType.SelectedValue.Key);
                if (type is null)
                {
                    return new AngularResponseModel<BankruptcyParticipantAngularModel>(null, Alert.GetIdInvalidForEnumAlert<BankruptcyParticipantType>(request.ParticipantType.SelectedValue.Key, "Participant type"));
                }
            }

            if (!(request.ServiceType?.SelectedValue?.Key is null))
            {
                var type = BankruptcyServiceType.GetFor(request.ServiceType.SelectedValue.Key);
                if (type is null)
                {
                    return new AngularResponseModel<BankruptcyParticipantAngularModel>(null, Alert.GetIdInvalidForEnumAlert<BankruptcyServiceType>(request.ServiceType.SelectedValue.Key, "Service type"));
                }
            }
            if (!request.IsProSe)
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var attorneyIds = request.Attorneys.Where(x => x.Selected).Select(x => x.Id).Distinct();
                foreach (var attorneyId in attorneyIds)
                {
                    var bankruptcyAttorney = _mediator.TryGetBankruptcyAttorney(attorneyId);
                    if (bankruptcyAttorney is null)
                    {
                        return new AngularResponseModel<BankruptcyParticipantAngularModel>(null, Alert.Failure("'" + attorneyId + "' is not a valid Attorney Id."));
                    }
                }
            }
            return Save(bankruptcyCase, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyParticipantAngularModel>>, IHavePopulateParticipantFieldsAngular
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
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
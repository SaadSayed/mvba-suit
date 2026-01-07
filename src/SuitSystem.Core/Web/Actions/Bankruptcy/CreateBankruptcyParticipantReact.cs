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
    public sealed class CreateBankruptcyParticipantReact : RequestHandler<CreateBankruptcyParticipantReact.Request, ReactResponseModel<BankruptcyParticipantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyParticipantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyParticipantReactModel> Create(BankruptcyCase bankruptcyCase, IHavePopulateParticipantFieldsReact request)
        {
            var participant = new Participant
            {
                BankruptcyCase = bankruptcyCase
            };

            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseParticipantReact.Request(participant, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyParticipantReactModel>(null, populateAlert);
            }

            participant.BankruptcyCase.Participants.Add(participant);

            var notification = _mediator.SaveToSqlServer(participant);
            foreach (var attorney in participant.Attorneys)
            {
                attorney.RepresentedParties.Add(participant);
                _mediator.SaveToSqlServer(attorney);
            }
            var alert = notification.ToAlert($"{participant.ParticipantType.Description} was successfully saved.");
            var model = _mediator.Send(new ConvertToBankruptcyParticipantReactModel.Request(participant)).Result;
            return new ReactResponseModel<BankruptcyParticipantReactModel>(model, alert);
        }

        protected override ReactResponseModel<BankruptcyParticipantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyParticipantReactModel>(null, alert);
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked

            return Create(bankruptcyCase, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyParticipantReactModel>>, IHavePopulateParticipantFieldsReact
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string Ssn { get; set; }
            [TsNull]
            public string CorporateTaxId { get; set; }
            [TsNull]
            public string Email { get; set; }
            [TsNull]
            public IList<string> AKAs { get; set; }
            [TsNull]
            public IList<string> FKAs { get; set; }
            public bool IsProSe { get; set; }
            [TsNull]
            public RequestUsAddressModel Address { get; set; }
            [TsNotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string ParticipantType { get; set; } = null;
            [TsNull]
            public string ServiceTypeKey { get; set; }
            [TsNull]
            public IList<string> LinkedAttorneys { get; set; }
            [TsNull]
            public RequestPhoneModel Fax { get; set; }
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
        }
    }
}
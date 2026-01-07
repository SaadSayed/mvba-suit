using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyParticipantReactModel : RequestHandler<ConvertToBankruptcyParticipantReactModel.Request, BankruptcyParticipantReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyParticipantReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyParticipantReactModel Convert(Participant participant)
        {
            var model = new BankruptcyParticipantReactModel();
            model.BankruptcyCaseId = participant.BankruptcyCase.Id.ToString();
            model.Id = participant.Id.ToString();
            model.Name = participant.Name;
            model.CorporateTaxId = participant.CorporateTaxId ?? "";
            model.Ssn = participant.SSN ?? "";
            var proseAttorney = participant.Attorneys.FirstOrDefault(x => x.IsProSe);
            model.IsProSe = !(proseAttorney is null);
            model.Address = _mediator.Send(new ConvertToReactUsAddressModel.Request(participant.Address)).Result;
            model.AKAs = participant.OtherNames.Where(y => y.NameType == AlternateNameType.AKA).Select(y => y.Name).ToList();
            model.FKAs = participant.OtherNames.Where(y => y.NameType == AlternateNameType.FKA).Select(y => y.Name).ToList();
            if (participant.ParticipantType == BankruptcyParticipantType.Debtor && !model.IsProSe || participant.ServiceType is null)
            {
                model.ServiceType = new KeyAndDescriptionReactModel("", "");
            }   
            else
            {
                model.ServiceType = new KeyAndDescriptionReactModel(participant.ServiceType);
            }

            if (participant.ParticipantType == BankruptcyParticipantType.Custom)
            {
                model.ParticipantType = string.IsNullOrEmpty(participant.CustomParticipantType) ? new KeyAndDescriptionReactModel(BankruptcyParticipantType.Custom) : new KeyAndDescriptionReactModel(BankruptcyParticipantType.Custom.Key, participant.CustomParticipantType);
            }
            else
            {
                model.ParticipantType = new KeyAndDescriptionReactModel(participant.ParticipantType);
            }

            model.Phone = _mediator.Send(new ConvertToReactPhoneModel.Request(participant.ParticipantType == BankruptcyParticipantType.Debtor && !model.IsProSe ? null : participant.Phone)).Result;
            model.Fax = _mediator.Send(new ConvertToReactPhoneModel.Request(participant.ParticipantType == BankruptcyParticipantType.Debtor ? null : participant.Fax)).Result;
            model.Email = participant.ParticipantType == BankruptcyParticipantType.Debtor && !model.IsProSe ? "" : participant.Email ?? "";
            model.LinkedAttorneys = participant.BankruptcyCase.Attorneys
                .Where(x => !x.IsProSe)
                .Where(x=>x.RepresentedParties.Select(y=>y.Id).Contains(participant.Id))
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => x.Id.ToString())
                .ToList();

            return model;
        }

        protected override BankruptcyParticipantReactModel Handle(Request request)
        {
            return Convert(request.Participant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyParticipantReactModel>
        {
            public Request(Participant participant)
            {
                Participant = participant;
            }

            public Participant Participant { get; }
        }
    }
}
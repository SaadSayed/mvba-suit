using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Pacer
{
    [UsedImplicitly]
    public sealed class MapPacerDataOtherParticipant : NotificationHandler<MapPacerDataRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapPacerDataOtherParticipant(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Populate(BankruptcyCase @case, PacerDataGroup group)
        {
            var participantType = group.First().Trim();
            var participant = new Participant
            {
                ParticipantType = BankruptcyParticipantType.GetFor(participantType).OrDefault()
            };
            if (participant.ParticipantType == BankruptcyParticipantType.Custom)
            {
                participant.CustomParticipantType = participantType;
            }

            participant.ServiceType = BankruptcyServiceType.GetDefaultFor(participant.ParticipantType.Description);
            _mediator.Send(new PopulatePacerDataParticipant.Request(group.Skip(1).ToList(), participant)).Wait();
            if (!string.IsNullOrEmpty(participant.Name))
            {
                @case.Participants.Add(participant);
            }
        }

        private static bool IsMatch(PacerDataGroup group)
        {
            return group.Types.Contains(PacerDataGroupType.OtherParticipant);
        }

        protected override void Handle(MapPacerDataRequest notification)
        {
            if (!IsMatch(notification.Group))
            {
                return;
            }

            notification.AnyMatched = true;
            Populate(notification.BankruptcyCase, notification.Group);
        }
    }
}
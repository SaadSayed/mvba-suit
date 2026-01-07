using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Pacer
{
	[UsedImplicitly]
	public sealed class MapPacerDataTrustee : NotificationHandler<MapPacerDataRequest>
	{
		private readonly IRepository _repository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapPacerDataTrustee(
			IRepository repository,
			IMediator mediator)
		{
			_repository = repository;
			_mediator = mediator;
		}

		public void Populate(BankruptcyCase @case, PacerDataGroup group, bool keepPartialCourt)
		{
			if (group.Any(x => x.TrimStart().StartsWith("TERMINATED")))
			{
				return;
			}
			var trustee = new Participant
				              {
					              ParticipantType = BankruptcyParticipantType.Trustee
				              };
			trustee.ServiceType = BankruptcyServiceType.GetDefaultFor(trustee.ParticipantType.Description);
			_mediator.Send(new PopulatePacerDataParticipant.Request(group.Skip(1).ToList(), trustee)).Wait();
			if (!string.IsNullOrEmpty(trustee.Name) && !string.IsNullOrEmpty(trustee.Address?.City))
			{
				var matchingTrustees = _repository.GetAll(new GetCommonTrusteeByNameAndCity(trustee.Name, trustee.Address.City)).ToList();
				if (matchingTrustees.Count == 1)
				{
					var commonBankruptcyTrustee = matchingTrustees.First();
					trustee.MapFrom(commonBankruptcyTrustee, x => x.Id);
				}
			}

			// they are notified by the court (PACER) so always default to electronic -per Aeridy
			trustee.ServiceType = BankruptcyServiceType.ElectronicNotification;

			@case.Participants.Add(trustee);
		}

		public bool IsMatch(PacerDataGroup group)
		{
			return group.Types.Contains(PacerDataGroupType.Trustee);
		}

		protected override void Handle(MapPacerDataRequest notification)
		{
			if (!IsMatch(notification.Group))
			{
				return;
			}
			notification.AnyMatched = true;
			Populate(notification.BankruptcyCase, notification.Group, notification.KeepPartialCourt);
		}
	}
}
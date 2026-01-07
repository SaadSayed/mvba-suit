using System.Linq;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Pacer
{
	[UsedImplicitly]
	public sealed class MapPacerDataAttorney : NotificationHandler<MapPacerDataRequest>
	{
		private readonly IRepository _repository;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapPacerDataAttorney(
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
			var name = _mediator.Send(new CorrectPacerName.Request(group.First().Trim().EndsWith("represented by") ? group.Skip(1).First() : group.First().TrimStart().Replace("represented by", "").Trim())).Result;
			var attorney = new BankruptcyAttorney
			               {
				               Name = name,
				               ServiceType = BankruptcyServiceType.ElectronicNotification,
				               Inactive = false
			               };
			var lastParticipant = @case.Participants.LastOrDefault();
			if (group.Types.Contains(PacerDataGroupType.ReferenceToPreviousAttorney))
			{
				var referencedAttorney = @case.Attorneys.FirstOrDefault(x => x.Name == name);
				if (!(referencedAttorney is null))
				{
					LinkParticipantAndAttorney(referencedAttorney, lastParticipant, group);
					referencedAttorney.ParticipantTypeIsUncertain = false;

					return;
				}

				// this is a reference to an attorney that was terminated above, or that
				// represented a terminated participant. Go find them.
				var previous = group.Previous;
				while (!(previous is null))
				{
					if (!previous.Types.Contains(PacerDataGroupType.LeadAttorney) &&
						!previous.Types.Contains(PacerDataGroupType.Attorney))
					{
						previous = previous.Previous;
						continue;
					}
					var itsName = _mediator.Send(new CorrectPacerName.Request(previous.First().Trim().EndsWith("represented by") ? previous.Skip(1).First() : previous.First().TrimStart().Replace("represented by", "").Trim())).Result;
					if (itsName != name)
					{
						previous = previous.Previous;
						continue;
					}
					// found it
					group = previous;
					break;
				}
			}
			if (group.Types.Contains(PacerDataGroupType.ProSeAttorney))
			{
				attorney.IsProSe = true;
				if (!(lastParticipant is null))
				{
					attorney.Name = lastParticipant.Name;
					attorney.Phone = lastParticipant.Phone;
				}
				LinkParticipantAndAttorney(attorney, lastParticipant, group);
				@case.Attorneys.Add(attorney);
				return;
			}

			var postAddressLines = group.Skip(1).Reverse().TakeWhile(x => !Regex.IsMatch(x, ", [A-Za-z]{2} [0-9]{5}")).Reverse().ToList();
			var addressAndFirmLines = group
				.Reverse()
				.Skip(postAddressLines.Count)
				.Reverse()
				.Skip(1)
				.ToList();
			if (addressAndFirmLines.Count > 2)
			{
				var firstLine = addressAndFirmLines.First().Trim();
				if (!char.IsDigit(firstLine.First()))
				{
					attorney.FirmName = firstLine;
					addressAndFirmLines = addressAndFirmLines.Skip(1).ToList();
				}
			}

			attorney.Address = _mediator.Send(new ParsePacerDataAddress.Request(addressAndFirmLines)).Result;

			if (postAddressLines.Any())
			{
				var phoneLine = postAddressLines.FirstOrDefault(x => Regex.IsMatch(x, @"^[0-9\(\)\- \t]+$"));
				if (!(phoneLine is null))
				{
					attorney.Phone = _mediator.Send(new ParsePacerDataPhone.Request(phoneLine)).Result;
					if (attorney.FirmName is null && postAddressLines[0] != phoneLine)
					{
						attorney.FirmName = postAddressLines[0];
					}
				}
				var faxLine = postAddressLines.FirstOrDefault(x => x.StartsWith("Fax"));
				if (!(faxLine is null))
				{
					attorney.Fax = _mediator.Send(new ParsePacerDataPhone.Request(faxLine.Split(':').Last())).Result;
				}
				var emailLine = postAddressLines.FirstOrDefault(x => x.StartsWith("Email"));
				if (!(emailLine is null))
				{
					var strings = emailLine.Split(':', '<', '>');
					var firstOrDefault = strings.FirstOrDefault(x=>x.Contains("@"));
					if (!(firstOrDefault is null))
					{
						attorney.Email = firstOrDefault.Trim();
					}
				}
			}

			if (!string.IsNullOrEmpty(attorney.Name) && string.IsNullOrEmpty(attorney.Address?.City) == false)
			{
				var matchingAttorneys = _repository.GetAll(new GetCommonBankruptcyAttorneyByNameAndCity(attorney.Name, attorney.Address.City)).ToList();
				if (matchingAttorneys.Count == 1)
				{
					var commonBankruptcyAttorney = matchingAttorneys.First();
					attorney.MapFrom(commonBankruptcyAttorney, x => x.Id);
				}
			}

			if (!(attorney.Address is null))
			{
                // ReSharper disable once PossibleNullReferenceException
                var match = @case.Attorneys.FirstOrDefault(x => x.Name == attorney.Name && !(x.Address is null) && x.Address.Street == attorney.Address.Street);
				if (!(match is null))
				{
					LinkParticipantAndAttorney(match, lastParticipant, group);
					match.ParticipantTypeIsUncertain = false;

					return;
				}
			}

			attorney.ServiceType = !string.IsNullOrEmpty(attorney.Email) ? BankruptcyServiceType.ElectronicNotification : BankruptcyServiceType.Mail;

			if (!group.IsIdentified || attorney.Email is null && (attorney.Address is null || string.IsNullOrEmpty(attorney.Address.City)))
			{
				attorney.ParticipantTypeIsUncertain = true;
			}

			LinkParticipantAndAttorney(attorney, lastParticipant, group);

			@case.Attorneys.Add(attorney);
		}

		private static void LinkParticipantAndAttorney([CanBeNull] BankruptcyAttorney attorney, [CanBeNull] Participant lastParticipant, [NotNull] PacerDataGroup group)
		{
			if (!(lastParticipant is null) && !(attorney is null))
			{
				TryToMarkPreviousQuestionableAttorneyIfAnyAsValid(attorney, lastParticipant, group);

				lastParticipant.Attorneys.Add(attorney);
			}
		}

		private static void TryToMarkPreviousQuestionableAttorneyIfAnyAsValid(BankruptcyAttorney attorney, Participant participant, PacerDataGroup group)
		{
			if (!group.IsIdentified)
			{
				return;
			}
			if (group.Types.Contains(PacerDataGroupType.ProSeAttorney) || group.Types.Contains(PacerDataGroupType.LeadAttorney))
			{
				return;
			}
			var lastAttorney = participant.Attorneys.LastOrDefault();
			if (lastAttorney is null)
			{
				return;
			}
			if (!lastAttorney.ParticipantTypeIsUncertain)
			{
				return;
			}
			if (ReferenceEquals(lastAttorney, attorney))
			{
				return;
			}
			lastAttorney.ParticipantTypeIsUncertain = false;
		}

		public bool IsMatch(PacerDataGroup group)
		{
			return new[]
			    {
				    PacerDataGroupType.LeadAttorney,
				    PacerDataGroupType.Attorney,
				    PacerDataGroupType.ReferenceToPreviousAttorney,
				    PacerDataGroupType.ProSeAttorney
			    }
			    .Any(x => group.Types.Contains(x));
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
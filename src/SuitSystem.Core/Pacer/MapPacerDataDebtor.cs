using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Pacer
{
	[UsedImplicitly]
	public sealed class MapPacerDataDebtor : NotificationHandler<MapPacerDataRequest>
	{
		private static readonly HashSet<string> DebtorTypeNameSuffixes = new HashSet<string>
		                                                                 {
			                                                                 "Debtor", // debtor, Debtors in Possession, Debtor-in-Possession
			                                                                 "Reorganized Debtor",
			                                                                 "Estate of the Post-Confirmation Debtor",
			                                                                 "Co-Debtor",
			                                                                 "Joint Debtor"
		                                                                 };
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapPacerDataDebtor(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void Populate(BankruptcyCase @case, PacerDataGroup group, bool keepPartialCourt)
		{
			var debtor = new Participant
			             {
				             ParticipantType = BankruptcyParticipantType.Debtor
            };
			debtor.ServiceType = BankruptcyServiceType.GetDefaultFor(debtor.ParticipantType.Description);
			_mediator.Send(new PopulatePacerDataParticipant.Request(group.Skip(1).ToList(), debtor)).Wait();
			RemoveDebtorTypeNameSuffix(debtor);
			var alternateNameMarkers = AlternateNameType.GetAll().Select(x => x.ParseKey).ToHashSet();
			var alternateNamesLines = group.Where(x => alternateNameMarkers.Contains(x.Split(' ').First())).ToList();

			foreach (var alternateName in alternateNamesLines.Select(line => _mediator.Send(new ParsePacerDataAlternateName.Request(line)).Result))
			{
				debtor.OtherNames.Add(alternateName);
			}

			var alternateBusinessNameMarkers = AlternateBusinessNameType.GetAll().Select(x => x.ParseKey).ToHashSet();
			var alternateBusinessNamesLines = group.Where(x => alternateBusinessNameMarkers.Contains(x.Split(' ').First())).ToList();

			foreach (var alternateBusinessName in alternateBusinessNamesLines.Select(line => _mediator.Send(new ParsePacerDataAlternateBusinessName.Request(line)).Result))
			{
				@case.OtherBusinessNames.Add(alternateBusinessName);
			}

			@case.Participants.Add(debtor);
		}

		private static void RemoveDebtorTypeNameSuffix(Participant debtor)
		{
			var lastComma = debtor.Name.LastIndexOf(',');
			if (lastComma == -1)
			{
				return;
			}
			var potentialDebtorType = debtor.Name.Substring(1 + lastComma).Trim();
			var match = DebtorTypeNameSuffixes.FirstOrDefault(x => potentialDebtorType.StartsWith(x, StringComparison.CurrentCultureIgnoreCase));
			if (match is null)
			{
				return;
			}
			debtor.Name = debtor.Name.Substring(0, lastComma);
		}

		public bool IsMatch(PacerDataGroup group)
		{
			return group.Types.Contains(PacerDataGroupType.Debtor);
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
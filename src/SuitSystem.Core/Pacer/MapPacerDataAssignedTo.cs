using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Pacer
{
	[UsedImplicitly]
	public sealed class MapPacerDataAssignedTo : NotificationHandler<MapPacerDataRequest>
	{
		public void Populate(BankruptcyCase @case, PacerDataGroup group, bool keepPartialCourt)
		{
			var assignedTo = group.SkipWhile(x => !x.StartsWith("Assigned to:")).FirstOrDefault();
			if (assignedTo is null)
			{
				return;
			}
			@case.Judge = assignedTo.Split(':').Last().Trim();
			var judgeTitleIndex = @case.Judge.IndexOf("Judge", StringComparison.CurrentCulture);
			if (judgeTitleIndex != -1)
			{
				@case.Judge = @case.Judge.Substring(judgeTitleIndex + "judge".Length).TrimStart();
			}
		}

		public bool IsMatch(PacerDataGroup group)
		{
			return group.Types.Contains(PacerDataGroupType.Chapter);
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
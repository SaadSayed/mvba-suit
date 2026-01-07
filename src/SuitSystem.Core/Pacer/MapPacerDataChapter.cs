using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Pacer
{
	[UsedImplicitly]
	public sealed class MapPacerDataChapter  : NotificationHandler<MapPacerDataRequest>
	{
		public void Populate(BankruptcyCase @case, PacerDataGroup group, bool keepPartialCourt)
		{
			var chapter = group.SkipWhile(x => !x.StartsWith("Assigned to:")).FirstOrDefault(x => x.ToLower().StartsWith("chapter"));
			if (chapter is null)
			{
				return;
			}
			@case.ChapterType = ChapterType.GetFor(chapter);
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
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Pacer
{
	[UsedImplicitly]
	public sealed class MapPacerDataAsset : NotificationHandler<MapPacerDataRequest>
	{
		public void Populate(BankruptcyCase @case, PacerDataGroup group, bool keepPartialCourt)
		{
			var asset = group.SkipWhile(x => !x.ToLower().Contains("asset")).FirstOrDefault(x => x.ToLower().Contains("asset"));
			if (asset is null)
			{
				@case.AssetType = AssetType.GetFor("").OrDefault();
				return;
			}
			@case.AssetType = AssetType.GetFor(asset).OrDefault();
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
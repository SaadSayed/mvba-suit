using System;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Pacer
{
	[UsedImplicitly]
	public sealed class MapPacerDataDateFiled : MediatR.NotificationHandler<MapPacerDataRequest>
	{
		public void Populate(BankruptcyCase @case, PacerDataGroup group, bool keepPartialCourt)
		{
			if (@case.DateFiled.HasValue)
			{
				return;
			}
			var dateLine = group.First(x => x.Contains("Date filed:")).Trim();
			string date;
			if (!dateLine.EndsWith(":"))
			{
				var dateIndex = dateLine.IndexOf("Date filed:", StringComparison.CurrentCulture);
				if (dateIndex > 0)
				{
					dateLine = dateLine.Substring(dateIndex);
				}
				date = dateLine.Split(':')[1].Trim();
			}
			else
			{
				var a = group.SkipWhile(x => !x.Contains("Date filed:")).ToList();
				var b = a.Skip(1).ToList();
				var c = b.SkipWhile(x => x.IsNullOrEmpty(true)).ToList();
				date = c.First().Trim();
			}
			@case.DateFiled = date.TryGetDate();
		}

		public bool IsMatch(PacerDataGroup group)
		{
			return group.Types.Contains(PacerDataGroupType.DateFiled);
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
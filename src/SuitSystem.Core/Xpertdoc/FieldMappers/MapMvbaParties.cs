using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	public interface IMapMvbaParties
	{
		void Map(IHaveMvbaParties t, Case @case);
	}

	[UsedImplicitly]
	public sealed class MapMvbaParties : NotificationHandler<MapTemplateDataRequest>, IMapMvbaParties
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapMvbaParties(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData.Case);
		}

		public void Map(IHaveMvbaParties t, Case @case)
		{
			var parties = _mediator.Send(new ConvertToPartyModelForTemplatesList.Request(@case.Parties)).Result;
			var mvbaParties = parties.Where(x => x.IsClient).ToList();
			t.MvbaParties = mvbaParties;
			t.MvbaPartiesExcludingPotentialIntervenors = mvbaParties.Where(x => !x.IsIntervenor || x.IsActualIntervenor).ToList();
			t.MvbaPlaintiffs = mvbaParties.Where(x => x.IsPlaintiff).ToList();
			t.MvbaActualIntervenors = mvbaParties.Where(x => x.IsActualIntervenor).ToList();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveMvbaParties;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.SelectedData);
		}
	}
}
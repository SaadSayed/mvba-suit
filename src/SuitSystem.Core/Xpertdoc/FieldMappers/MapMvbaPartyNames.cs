using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapMvbaPartyNames : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
		public MapMvbaPartyNames(
			IMediator mediator)
		{
		    _mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
	    {
		    Map(t, selectedData);
	    }

	    private void Map(IHaveMvbaPartyNames t, SelectedData selectedData)
	    {
		    var mvbaClients = selectedData.Case.Parties.Where(x => x.ClientType == ClientType.MvbaClient).ToList();
		    t.MvbaPartyNames = _mediator.Send(new ConvertToPartyModelForTemplatesList.Request(mvbaClients)).Result.Select(x => x.Name).ToList();
		    var collectingFor = mvbaClients.Select(party => _mediator.Send(new BuildCollectingForDescriptionForDocument.Request(party)).Result).ToList();
		    t.MvbaCollectingForList = collectingFor;
		    t.MvbaPlaintiffNames = selectedData.Case.Plaintiffs.Where(x => x.ClientType == ClientType.MvbaClient).Select(x => x.Name).ToList();
		    t.MvbaIntervenorNames = selectedData.Case.Intervenors.Where(x => x.ClientType == ClientType.MvbaClient).Select(x => x.Name).ToList();
	    }

	    private static bool IsMatch(object target)
		{
			return target is IHaveMvbaPartyNames;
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
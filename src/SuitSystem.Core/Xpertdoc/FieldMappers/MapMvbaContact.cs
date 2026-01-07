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
	public sealed class MapMvbaContact : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapMvbaContact(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData);
		}

		private void Map(IHaveMvbaContact t, TemplateData.TemplateData templateData)
		{
			if (!templateData.Sale.Tracts.Any())
			{
				return;
			}

			var tractPropertyAccount = TractPropertyAccountFilter.Active.GetFrom(templateData.Sale.Tracts.First().Tract).FirstOrDefault();
			var contact = _mediator.Send(new ConvertToMvbaContactModelForTemplates.Request(tractPropertyAccount?.Jurisdiction ?? new Jurisdiction())).Result;
			t.MvbaContact = contact;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveMvbaContact;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.TemplateData, notification.SelectedData);
		}
	}
}
using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapLegalAssistant : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapLegalAssistant(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveLegalAssistant t, SelectedData selectedData)
		{
			var resolvedLegalAssistant = _mediator.Send(new TryResolveLegalAssistantAlias.Request(selectedData.Case.LegalAssistant)).Result;
			t.LegalAssistant = new LegalAssistantModelForTemplates
			{
				Name = resolvedLegalAssistant?.Name,
				// ReSharper disable once ConstantConditionalAccessQualifier
				Phone = (resolvedLegalAssistant?.Phone ?? resolvedLegalAssistant?.Office?.PhoneNumber).ToNonNull().ToString()
			};
		}

		private static bool IsMatch(object target, SelectedData selectedData)
		{
			if (!(target is IHaveLegalAssistant))
			{
				return false;
			}
			return !(selectedData.Case.LegalAssistant is null);
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target, notification.SelectedData))
			{
				return;
			}

			MapTo(notification.Target, notification.SelectedData);
		}
	}
}
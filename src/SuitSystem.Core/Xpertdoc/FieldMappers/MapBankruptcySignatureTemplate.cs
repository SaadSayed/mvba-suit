using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapBankruptcySignatureTemplate : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapBankruptcySignatureTemplate(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveBankruptcySignatureTemplate t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var claimant = selectedData.Claimant;
			t.SignatureTemplate = new BankruptcySignatureModelForTemplates
			{
				SigningAttorney = _mediator.Send(new ConvertToAttorneyModelForTemplates.Request(templateData.SigningAttorney, null, selectedData.DocumentType, templateData.IncludeSignature)).Result,
				SignDate = ThreePartDateFormats.FormatDate_February_9_COMMA_2012(templateData.SignDay, templateData.SignMonth, templateData.SignYear),
				AttorneysFor = claimant is null && selectedData.Claimants.Count > 1 ? "Claimants" : "Claimant",
				Claimants = claimant is null ? selectedData.Claimants.Select(x => x.Jurisdiction.PlaintiffLongName).ToList().CombineAsEnglishSentence() : claimant.Jurisdiction.PlaintiffLongName,
                CourtState = selectedData.BankruptcyCase.Court.State.Description
			};
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveBankruptcySignatureTemplate;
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
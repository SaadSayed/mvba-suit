using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapCertifiedMailFor : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapCertifiedMailFor(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveCertifiedMailFor t, SelectedData selectedData)
		{
			var documentType = selectedData.DocumentType;
			var useMailingAddress = !(documentType == DocumentType.CertifiedMailCardWithServiceAddress ||
			                          documentType == DocumentType.CertifiedMailLogWithServiceAddress ||
			                          documentType == DocumentType.CertificateOfServiceWithServiceAddress);
			var includeAliasesAndInformation = documentType == DocumentType.CertifiedMailCardWithServiceAddress ||
			                                   documentType == DocumentType.CertifiedMailLogWithServiceAddress ||
			                                   documentType == DocumentType.CertificateOfServiceWithServiceAddress;
			var certifiedMailForDefendants = _mediator.Send(new ConvertDefendantsToCertifiedMailModelForTemplatesList.Request(selectedData.Defendants, useMailingAddress, includeAliasesAndInformation)).Result;
			var certifiedMailForAttorneys = _mediator.Send(new ConvertAttorneysToCertifiedMailModelForTemplatesList.Request(selectedData.CaseAttorneys)).Result;
			// ReSharper disable once IdentifierTypo
			var certifiedMailFors = certifiedMailForDefendants.Concat(certifiedMailForAttorneys).ToList();
			t.CertifiedMailFor = certifiedMailFors;
			if (certifiedMailFors.Any())
			{
				var lastCertifiedMailFor = certifiedMailFors.Last();
				lastCertifiedMailFor.AddPageBreak = false;
				lastCertifiedMailFor.AddPageBreakForDefendantsGroupedByCase = false;
			}
		}

		private static bool IsMatch(object target, SelectedData selectedData)
		{
			if (!(target is IHaveCertifiedMailFor))
			{
				return false;
			}
			return selectedData.DocumentType.Category == DocumentCategory.CertifiedMail;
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
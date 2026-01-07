using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapLeadPlaintiffAddress : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveLeadPlaintiffAddress t, SelectedData selectedData)
		{
			var leadPlaintiff = selectedData.Case.Plaintiffs.OrderBy(x => x.DisplayOrderNumber).FirstOrDefault(x => !x.Inactive);
			if (leadPlaintiff is null)
			{
				throw new TemplateGenerationException("There are no Plaintiffs or all have been dismissed.");
			}

			if (!(leadPlaintiff.ClientSubjurisdiction is null))
			{
				if (leadPlaintiff.ClientSubjurisdiction.Jurisdiction.MailingAddress is null)
				{
					throw new TemplateGenerationException("The lead Plaintiff's Jurisdiction does not have a Mailing Address.");
				}

				t.LeadPlaintiffAddress = $"{leadPlaintiff.Name}, {leadPlaintiff.ClientSubjurisdiction.Jurisdiction.MailingAddress.FormatUsingCommaSeparator()}";
			}
			else
			{
				if (!(leadPlaintiff.ExternalAttorney is null))
				{
					t.LeadPlaintiffAddress = $"{leadPlaintiff.Name}, {leadPlaintiff.ExternalAttorney.Address?.FormatUsingCommaSeparator() ?? ""}";
				}
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveLeadPlaintiffAddress;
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
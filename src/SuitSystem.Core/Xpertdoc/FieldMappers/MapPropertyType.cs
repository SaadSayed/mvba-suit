using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	public sealed class MapPropertyType : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHavePropertyType t, SelectedData selectedData)
        {
            if (selectedData.Claimant is null)
            {
                return;
            }

            // only use the tracts that the user selected
            var selectedTracts = selectedData.ClaimantTracts;

            // and only Tracts that belong to this claimant - selectedData.ClaimantTracts is combined list possibly across multiple claimants
            // -- there's a jurisdiction on the claimant and on property account, match those
            // and only use Tracts where any property account has any tax records
            var selectedTractsForClaimantThatHaveTaxRecords = selectedTracts
                .Where(x => x.BankruptcyPropertyAccounts.Any(y => y.Jurisdiction == selectedData.Claimant.Jurisdiction))
                .Where(x => x.BankruptcyPropertyAccounts.Any(y=> selectedData.DocumentType.TaxRecordSource.GetBankruptcyTaxRecords(selectedData, y).Any()))
                .ToList();

            var accountTypes = selectedTractsForClaimantThatHaveTaxRecords
                .Select(x => x.AccountType)
                .Distinct()
                .ToList();

            t.IsRealProperty = accountTypes.Any(x => x == PropertyAccountType.Real);
			t.IsOtherProperty = accountTypes.Any(x => x != PropertyAccountType.Real);
		}

		private static bool IsMatch(object target)
		{
			return target is IHavePropertyType;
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
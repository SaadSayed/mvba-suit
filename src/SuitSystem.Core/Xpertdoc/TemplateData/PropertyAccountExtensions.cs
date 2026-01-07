using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

using Address = SuitSystem.Core.Common.Messaging.SuitSystem.Messages.Address;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	public static class PropertyAccountExtensions
	{
		[CanBeNull]
		public static string MaskedAccountNumber([NotNull] this PropertyAccount propertyAccount, Jurisdiction jurisdiction)
		{
			var accountNumber = propertyAccount.AccountNumber;
			if (string.IsNullOrEmpty(accountNumber))
			{
				return accountNumber;
			}

			var propertyType = propertyAccount.PropertyType;
			if (propertyType is null)
			{
				return accountNumber;
			}

			var jurisdictionPropertyType = jurisdiction.JurisdictionPropertyTypes.FirstOrDefault(x => x.Description == propertyType);
			if (jurisdictionPropertyType is null)
			{
				return accountNumber;
			}

			var mask = jurisdictionPropertyType.AccountNumberMask;
			var rightJustified = jurisdictionPropertyType.AcctMaskRightJustified;
			accountNumber = Utility.AddFormatting(accountNumber, mask, rightJustified);
			return accountNumber;
		}

		[CanBeNull]
		public static string MaskedGeoNumber([NotNull] this PropertyAccount propertyAccount, [NotNull] Jurisdiction jurisdiction)
		{
			var geoNumber = propertyAccount.GeoNumber;
			var propertyType = propertyAccount.PropertyType;
			if (propertyType is null)
			{
				return geoNumber;
			}
			if (string.IsNullOrEmpty(geoNumber))
			{
				return geoNumber;
			}
			var jurisdictionPropertyType = jurisdiction.JurisdictionPropertyTypes.FirstOrDefault(x => x.Description == propertyType);
			if (jurisdictionPropertyType is null)
			{
				return geoNumber;
			}

			var mask = jurisdictionPropertyType.GeoNumberMask;
			var rightJustified = jurisdictionPropertyType.GeoMaskRightJustified;
			geoNumber = Utility.AddFormatting(geoNumber, mask, rightJustified);
			return geoNumber;
		}

		[CanBeNull]
		public static Address MostRecentAddress([NotNull] this PropertyAccount propertyAccount)
		{
			// Tax Roll Address or MVBA Address with the most recent effective date
			if (!(propertyAccount.TaxRollOwner is null))
			{
				if (!(propertyAccount.MvbaOwner?.Address is null) && !(propertyAccount.TaxRollOwner.Address is null))
				{
					return propertyAccount.MvbaOwner.Address.EffectiveDate >= propertyAccount.TaxRollOwner.Address.EffectiveDate ? propertyAccount.MvbaOwner.Address : propertyAccount.TaxRollOwner.Address;
				}
				return propertyAccount.TaxRollOwner.Address;
			}
			return propertyAccount.MvbaOwner?.Address;
		}

		[CanBeNull]
		public static Owner MostRecentOwner([NotNull] this PropertyAccount propertyAccount)
		{
			// Tax Roll Address or MVBA Address with the most recent effective date
            if (!(propertyAccount.MvbaOwner?.Address is null) && !(propertyAccount.TaxRollOwner.Address is null))
            {
                return propertyAccount.MvbaOwner.Address.EffectiveDate >= propertyAccount.TaxRollOwner.Address.EffectiveDate ? propertyAccount.MvbaOwner : propertyAccount.TaxRollOwner;
            }
            return propertyAccount.TaxRollOwner;
        }

		[CanBeNull]
		public static PropertyAccountHistory MostRecentCommentHistoryRecord(this PropertyAccount enterprisePropertyAccount)
		{
			var propertyAccountHistoryRecords = enterprisePropertyAccount.History;
			if (propertyAccountHistoryRecords.Count == 0)
			{
				return null;
			}
			var mostRecentCommentHistoryRecord = propertyAccountHistoryRecords
				.Where(x => x.TypeCode == PropertyAccountHistoryType.Comment.Description)
				.Where(x => !x.DeletedDate.HasValue)
				.OrderByDescending(x => x.EventDate)
				.FirstOrDefault();

			return mostRecentCommentHistoryRecord;
		}
	}
}
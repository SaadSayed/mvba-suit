using System;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Xpertdoc;

using Address = SuitSystem.Core.Domain.Address;
using State = SuitSystem.Core.Common.Constants.State;

namespace SuitSystem.Core.Extensions
{
    public static class AddressExtensions
	{
		public static bool IsValid(this Address address)
		{
			return !string.IsNullOrEmpty(address?.Street);
		}
		public static bool CanPrintLabel(this Address address)
		{
            if (address is null)
            {
                return false;
            }

            if (address.Street.IsNullOrEmpty(true))
            {
                return false;
            }
            if (address.City.IsNullOrEmpty(true))
            {
                return false;
            }
            if (address.State is null)
            {
                return false;
            }
            if (address.ZipCode.IsNullOrEmpty(true))
            {
                return false;
            }

            return true;
        }

		[CanBeNull]
		public static Owner ToOwner([CanBeNull] this string rawAddress)
		{
			if (rawAddress is null)
			{
				return null;
			}
			var addressSplits = rawAddress.Split('|');
			var address = new Common.Messaging.SuitSystem.Messages.Address();
			if (!addressSplits.Any())
			{
				return null;
			}

			var addressArray = addressSplits.ToArray();
			var nameSplits = addressArray[0].Split(new[] { "-#-" }, StringSplitOptions.None);
			var name1 = nameSplits[0];
			if (nameSplits.Length > 1)
			{
				address.CareOf = nameSplits[1];
			}
			if (addressArray.Length >= 2)
			{
				address.Street = addressArray[1];
			}
			if (addressArray.Length >= 3)
			{
				address.City = addressArray[2];
			}
			if (addressArray.Length >= 4)
			{
				address.State = addressArray[3];
			}
			if (addressArray.Length >= 5)
			{
				address.ZipCode = addressArray[4];
			}
			if (addressArray.Length >= 6)
			{
				var zipArray = addressArray[5].Split('-');
				if (zipArray.Length >= 1)
				{
					address.ZipCode = zipArray[0];
				}
				if (zipArray.Length >= 2)
				{
					address.ZipPlus = zipArray[1];
				}
			}
			var owner = new Owner
			{
				Name = name1,
				Address = address
			};
			return owner;
		}

		public static string FormatAddress([CanBeNull] this string rawAddress)
		{
            var owner = rawAddress?.ToOwner();
			if (owner?.Address is null)
			{
				return "";
			}

			var letterAddress = TemplateAddressUtility.ToLetterAddress(owner.Address.CareOf, owner.Address.Street, owner.Address.City, ConvertToContactDetailState.Convert(State.GetFor(owner.Address.State)), null, false, "", owner.Address.ZipCode, owner.Address.ZipPlus, "", "");
			var formattedAddress = new StringBuilder();
			formattedAddress.AppendLine(owner.Name);
			formattedAddress.AppendLine(letterAddress);
			return formattedAddress.ToString();
		}
	}
}
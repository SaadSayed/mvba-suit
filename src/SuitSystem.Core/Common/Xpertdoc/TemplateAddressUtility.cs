using System;
using System.Text;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Common.Xpertdoc
{
	public static class TemplateAddressUtility
	{
		private static void Add([NotNull] StringBuilder items, [CanBeNull] string item, [NotNull] Func<string, bool> test, [NotNull] string separator)
		{
			Add(items, item, test, null, null, separator);
		}

		private static void Add([NotNull] StringBuilder items, [CanBeNull] string item, [NotNull] Func<string, bool> test, [CanBeNull] string prefix, [CanBeNull] string suffix, [NotNull] string separator)
		{
            if (item is null)
            {
                return;
            }
			if (test(item))
			{
				if (items.Length > 0)
				{
					items.Append(separator);
				}
                Append(items, item, prefix, suffix);
			}
		}

		private static void Append([NotNull] StringBuilder items, [NotNull] string item, [CanBeNull] string prefix, [CanBeNull] string suffix)
		{
			items.Append($"{prefix ?? ""}{item}{suffix ?? ""}");
		}

        [NotNull]
		public static string ToInlineAddress([CanBeNull] string careOf, [CanBeNull] string street, [CanBeNull] string city, [CanBeNull] ContactDetailsState state, [CanBeNull] string countryName, bool isForeign, [CanBeNull] string county, [CanBeNull] string postalCode, [CanBeNull] string zipPlus, [CanBeNull] string phoneNumber, [CanBeNull] string faxNumber, [NotNull] string separator, bool stateCodeInsteadOfStateName = false)
		{
			// county, state zip-zipplus Telephone Number Fax Number

			// OR

			// street separator city separator county, state zip-zipplus Telephone Number Fax Number

			// OR

			// street separator city, state zip-zipplus Telephone Number Fax Number

			// OR, if foreign

			// street separator city, state postalcode Country Telephone Number Fax Number

			var addressBuilder = new StringBuilder();

			Add(addressBuilder, careOf, x => !string.IsNullOrEmpty(x), separator);
			Add(addressBuilder, street, x => !string.IsNullOrEmpty(x), separator);
			var isMexico = isForeign && countryName == Country.Mexico.Description;
			var stateText = stateCodeInsteadOfStateName ? state?.StateCode : state?.Name;
			if (isMexico)
			{
				// in Mexico addresses postal code comes BEFORE the city see https://www.bitboost.com/ref/international-address-formats/mexico/
				Update(addressBuilder, postalCode, x => !string.IsNullOrEmpty(x), separator, " ");
			}
			Add(addressBuilder, city, x => !string.IsNullOrEmpty(x), isMexico ? "" : separator);
			if (!isForeign)
			{
				Add(addressBuilder, county, x => !string.IsNullOrEmpty(x), null, $" {State.GetStateByName(state?.Name).OrDefault().CountyDescriptor}, ", string.IsNullOrEmpty(city) ? separator : ", ");
				Update(addressBuilder, stateText, x => !(x is null), string.IsNullOrEmpty(county) ? ", " : null, null);
			}
			else
			{
				Update(addressBuilder, stateText, x => !(x is null), ", ", null);
			}

			if (!isMexico)
			{
				Update(addressBuilder, postalCode, x => !string.IsNullOrEmpty(x), string.IsNullOrEmpty(stateText) && !isForeign ? "" : " ", null);
			}

			if (!isForeign)
			{
				Update(addressBuilder, zipPlus, x => !string.IsNullOrEmpty(postalCode) && !string.IsNullOrEmpty(x), "-", null);
			}
			if (isForeign)
			{
				Update(addressBuilder, countryName, x => !(x is null), separator, null);
			}
			Add(addressBuilder, phoneNumber, x => !string.IsNullOrEmpty(x), separator);
			Add(addressBuilder, faxNumber, x => !string.IsNullOrEmpty(x), "Fax: ", null, separator);

			return addressBuilder.ToString();
		}

		public static string ToLetterAddress([CanBeNull] string careOf, [CanBeNull] string street, [CanBeNull] string city, [CanBeNull] ContactDetailsState state, [CanBeNull] string countryName, bool isForeign, [CanBeNull] string county, [CanBeNull] string postalCode, [CanBeNull] string zipPlus, [CanBeNull] string phoneNumber, [CanBeNull] string faxNumber, bool stateCodeInsteadOfStateName = false)
		{
			var separator = Environment.NewLine;
			// county, state zip-zipplus
			// Telephone Number
			// Fax Number
			// OR

			// street separator
			// city separator
			// county, state zip-zipplus
			// Telephone Number
			// Fax Number

			// OR

			// street separator
			// city, state zip-zipplus
			// Telephone Number
			// Fax Number

			// OR, if foreign, see: https://www.usps.com/send/international-addressing-tips.htm

			// street separator
			// city, state postalcode
			// country name
			// Telephone Number
			// Fax Number

			var addressBuilder = new StringBuilder();

			Add(addressBuilder, careOf, x => !string.IsNullOrEmpty(x), separator);
			Add(addressBuilder, street, x => !string.IsNullOrEmpty(x), separator);
			var stateText = stateCodeInsteadOfStateName ? state?.StateCode : state?.Name;
			var isMexico = isForeign && countryName == Country.Mexico.Description;
			if (isMexico)
			{
				// in Mexico addresses postal code comes BEFORE the city see https://www.bitboost.com/ref/international-address-formats/mexico/
				Update(addressBuilder, postalCode??" ", x => true, separator, " "); // need the space even if the postal code is empty
			}
			Add(addressBuilder, city, x => !string.IsNullOrEmpty(x), isMexico ? "" : separator);
			if (!isForeign)
			{
				Add(addressBuilder, county, x => !string.IsNullOrEmpty(x), null, $" {State.GetStateByName(state?.Name).OrDefault().CountyDescriptor}, ", ", ");
				Update(addressBuilder, stateText, x => !(x is null), string.IsNullOrEmpty(county) ? ", " : null, null);
			}
			else
			{
				Update(addressBuilder, stateText, x => !(x is null), ", ", "");
			}

			if (!isMexico)
			{
				Update(addressBuilder, postalCode, x => !string.IsNullOrEmpty(x), string.IsNullOrEmpty(stateText) && !isForeign ? "" : " ", null);
			}

			if (!isForeign)
			{
				Update(addressBuilder, zipPlus, x => !string.IsNullOrEmpty(postalCode) && !string.IsNullOrEmpty(x), "-", null);
			}
			if (isForeign)
			{
				Update(addressBuilder, countryName, x => !(x is null), separator, null);
			}
			Add(addressBuilder, phoneNumber, x => !string.IsNullOrEmpty(x), separator);
			Add(addressBuilder, faxNumber, x => !string.IsNullOrEmpty(x), "Fax: ", null, separator);

			return addressBuilder.ToString();
		}

		private static void Update([NotNull] StringBuilder items, [CanBeNull] string item, [NotNull] Func<string, bool> test, [CanBeNull] string prefix, [CanBeNull] string suffix)
		{
            if (item is null)
            {
                return;
            }
			if (test(item))
			{
				Append(items, item, prefix, suffix);
			}
		}
	}
}
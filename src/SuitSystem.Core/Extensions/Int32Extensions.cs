using System;
using System.Text;

using JetBrains.Annotations;

using MvbaCore.Extensions;

namespace SuitSystem.Core.Extensions
{
	public static class Int32Extensions
	{
		public const string Base21Tokens = "QWRTYPSDFGHJKLZXCVBNM";
		private const string CaseNumberTokens = "ZQPVMJ67B9";

		public static string ToBase21(this int number)
		{
			// adapted from wikipedia: http://en.wikipedia.org/wiki/Hexavigesimal
			var converted = "";
			do
			{
				var remainder = number % Base21Tokens.Length;
				converted = Base21Tokens[remainder] + converted;
				number /= Base21Tokens.Length;
			} while (number > 0);

			return converted;
		}

		public static string ToUniqueKey(this int number)
		{
			var shifted = number << 7;
			var base21 = shifted.ToBase21();
			var num = number;
			var sb = new StringBuilder();
			base21.Length.Times(i =>
				{
					if (i > 0)
					{
						sb.Append(CaseNumberTokens[num % 10]);
						num /= 10;
					}
					sb.Append(base21[i]);
				});
			return sb.ToString();
		}

		public static string ChooseSingularOrPlural(this int number, string ifSingular, string ifPlural)
		{
			return number == 1 ? ifSingular : ifPlural;
		}

        [NotNull]
        public static Tuple<int?, Alert> TryGetYearOrAlert(this int? taxYear, string fieldDescription = "tax year")
        {
            if (!taxYear.HasValue)
            {
                return new Tuple<int?, Alert>(null, Alert.Failure("'' is not a valid " + fieldDescription + "."));
            }

            return taxYear.Value.TryGetYearOrAlert(fieldDescription);
        }

        [NotNull]
        public static Tuple<int?, Alert> TryGetYearOrAlert(this int taxYear, string fieldDescription = "tax year")
        {
            if (taxYear < Constants.Years.MinDateYear)
            {
                return new Tuple<int?, Alert>(null, Alert.Failure(fieldDescription.ToTitleCase() + " cannot be earlier than " + Constants.Years.MinDateYear));
            }


            if (taxYear > Constants.Years.MaxDateYear)
            {
                return new Tuple<int?, Alert>(null, Alert.Failure(fieldDescription.ToTitleCase() + " cannot be after " + Constants.Years.MaxDateYear));
            }

            return new Tuple<int?, Alert>(taxYear, null);
        }

        [NotNull]
        public static Tuple<int?, Alert> TryGetMonthOrAlert(this int? month, string fieldDescription = "month")
        {
            if (!month.HasValue)
            {
                return new Tuple<int?, Alert>(null, Alert.Failure("'' is not a valid " + fieldDescription + "."));
            }

            if (month < 1)
            {
                return new Tuple<int?, Alert>(null, Alert.Failure(fieldDescription.ToTitleCase() + " cannot be less than 1"));
            }


            if (month > 12)
            {
                return new Tuple<int?, Alert>(null, Alert.Failure(fieldDescription.ToTitleCase() + " cannot be greater than 12"));
            }

            return new Tuple<int?, Alert>(month, null);
        }

    }
}
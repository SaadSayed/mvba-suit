using System.Linq;
using System.Text;

using JetBrains.Annotations;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenPhone
	{
        [CanBeNull]
		public string Number { get; set; }
        [CanBeNull]
        public string Extension { get; set; }

		public override string ToString()
		{
			var result = new StringBuilder();
			if (!string.IsNullOrEmpty(Number))
            {
                var digits = Number.Where(char.IsDigit).ToArray();
                var isValidNumber = long.TryParse(new string(Number.Where(char.IsDigit).ToArray()), out var phoneNumber);
                if (isValidNumber && (digits.Length == 7 || digits.Length == 10))
                {
                    switch (digits.Length)
                    {
                        case 7:
                            result.Append($"{phoneNumber:###-####}");
                            break;
                        case 10:
                            result.Append($"{phoneNumber:(###) ###-####}");
                            break;
                    }
                }
                else
                {
                    result.Append(Number);
                }
            }
			if (!string.IsNullOrEmpty(Extension))
			{
				result.Append(", ext. " + Extension);
			}
			return result.ToString();
		}
	}
}
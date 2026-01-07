using System.Linq;
using System.Text;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings.Components;

namespace SuitSystem.Core.Common.Persistence.Domain
{
	public class Phone : Component<Phone>
	{
		private string _number;
		[ComponentKey]
		[TrimmedValueMaxLength(PhoneMap.ExtensionMaxLength)]
        [CanBeNull]
        public string Extension { get; set; }

		[ComponentKey]
		[TrimmedValueMaxLength(PhoneMap.NumberMaxLength)]
        [CanBeNull]
		public string Number
		{
			get => _number;
			set => _number = value is null ? null : new string(value.Where(char.IsDigit).ToArray());
		}

		public override string ToString()
		{
			var result = new StringBuilder();
			if (!string.IsNullOrEmpty(Number))
			{
				var isValidNumber = long.TryParse(new string(Number.Where(char.IsDigit).ToArray()), out var phoneNumber);
                result.Append(isValidNumber ? $"{phoneNumber:(###) ###-####}" : Number);
			}
			if (!string.IsNullOrEmpty(Extension))
			{
				result.Append(", ext. " + Extension);
			}
			return result.ToString();
		}
	}
}
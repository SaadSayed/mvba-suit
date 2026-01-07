using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Extensions
{
	public static class PhoneExtensions
	{
		public static bool IsValid([CanBeNull] this Phone phone)
		{
			return !string.IsNullOrEmpty(phone?.Number?.Trim());
		}
	}
}
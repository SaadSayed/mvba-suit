using FastReflection;

using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.Interfaces;

namespace SuitSystem.Core.Common.Persistence.Validation.Validators
{
	public class InRangePropertyValueValidator : IPropertyValueValidator
	{
		public Notification Validate<T>(IPropertyMetaData metaData, T domain)
		{
			if (!(metaData.MaxValue is null) && !(metaData.MinValue is null))
			{
				var fastProperty = new FastProperty<T, int>(metaData.PropertyInfo);
				var value = fastProperty.Get(domain);

				return WarnIfValueIsNotInRange(value, metaData.MinValue.Value, metaData.MaxValue.Value, metaData.Name);
			}
			return Notification.Empty;
		}

		private static Notification WarnIfValueIsNotInRange(int value, int minValue, int maxValue, [NotNull] string businessObjectPropertyName)
		{
			if (value < minValue || value > maxValue)
			{
				return Notification.WarningFor("{0} must be between {1} and {2}", businessObjectPropertyName, minValue, maxValue);
			}
			return Notification.Empty;
		}
	}
}
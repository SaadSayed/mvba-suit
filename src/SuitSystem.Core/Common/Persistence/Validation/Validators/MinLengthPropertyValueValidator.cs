using FastReflection;

using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.Interfaces;

namespace SuitSystem.Core.Common.Persistence.Validation.Validators
{
	public class MinLengthPropertyValueValidator : IPropertyValueValidator
	{
		public Notification Validate<T>(IPropertyMetaData metaData, T domain)
		{
			if (!(metaData.MinLength is null))
			{
				var fastProperty = new FastProperty<T, string>(metaData.PropertyInfo);
				var value = fastProperty.Get(domain);

				if (!(value is null))
				{
					var limit = metaData.MinLength.Value;
					if (value.Length < limit)
					{
						return Notification.WarningFor("{0} must be at least {1} characters long.", metaData.Name, limit);
					}
				}
			}

			return Notification.Empty;
		}
	}

	[UsedImplicitly]
	public class MinValueValidator : IPropertyValueValidator
	{
		public Notification Validate<T>(IPropertyMetaData metaData, T domain)
		{
			var fastProperty = new FastProperty<T, string>(metaData.PropertyInfo);
			if (int.TryParse(fastProperty.Get(domain), out var value))
			{
				if (value > metaData.MinValue)
				{
					return Notification.Empty;
				}
			}
			return Notification.WarningFor("{0} must be higher than or equal to {1}.", metaData.Name, metaData.MinValue);
		}
	}
}
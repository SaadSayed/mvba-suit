using FastReflection;

using MvbaCore;
using MvbaCore.Interfaces;

namespace SuitSystem.Core.Common.Persistence.Validation.Validators
{
	public class NotNullPropertyValueValidator : IPropertyValueValidator
	{
		public Notification Validate<T>(IPropertyMetaData metaData, T domain)
		{
			if (metaData.IsRequired)
			{
				var fastProperty = new FastProperty<T>(metaData.PropertyInfo);
				var value = fastProperty.Get(domain);

				if (value is null)
				{
					return Notification.WarningFor("{0} is required.", metaData.Name);
				}
			}
			return Notification.Empty;
		}
	}
}
using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.Interfaces;

namespace SuitSystem.Core.Common.Persistence.Validation.Validators
{
	public interface IPropertyValueValidator
	{
		[NotNull]
		Notification Validate<T>([NotNull] IPropertyMetaData metaData, [NotNull] T domain);
	}
}
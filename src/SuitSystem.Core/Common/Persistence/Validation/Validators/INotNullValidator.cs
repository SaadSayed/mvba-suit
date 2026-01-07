using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Persistence.Validation.Validators
{
	public interface INotNullValidator
	{
		[NotNull]
		Notification Validate<T>([CanBeNull] T input, [NotNull] string businessDescription,
			[NotNull] string contextDescription);
	}
}
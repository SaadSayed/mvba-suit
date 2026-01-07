using MvbaCore;

namespace SuitSystem.Core.Common.Persistence.Validation.Validators
{
	// ReSharper disable once ClassNeverInstantiated.Global
	public class NotNullValidator : INotNullValidator
	{
		public Notification Validate<T>(T input, string businessDescription, string contextDescription)
		{
			if (ReferenceEquals(input, null))
			{
				return Notification.ErrorFor("{0} cannot be null in {1}", businessDescription, contextDescription);
			}
			return Notification.Empty;
		}
	}
}
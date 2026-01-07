using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;

namespace SuitSystem.Tests
{
	public static class Constants
	{
		public static class MvbaAddress
		{
			public static Address AsDomainAddress => new Address
			{
				Street = "700 Jeffrey Way",
				City = "Round Rock",
				State = State.Texas,
				ZipCode = "78665",
				ZipPlus = "2417"
			};
		}
	}
}
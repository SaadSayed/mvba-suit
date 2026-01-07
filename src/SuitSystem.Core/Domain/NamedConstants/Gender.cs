using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class Gender : NamedConstant<Gender>
	{
		[DefaultKey]
		public static readonly Gender Male = new Gender("male", "Male");
		public static readonly Gender Female = new Gender("female", "Female");

		private Gender(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
	}
}
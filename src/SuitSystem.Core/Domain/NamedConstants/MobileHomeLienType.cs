using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class MobileHomeLienType : NamedConstant<MobileHomeLienType>
	{
		public static readonly MobileHomeLienType MobileHomeOnly = new MobileHomeLienType("MobileHomeOnly", "PP Mobile Home Only");
		public static readonly MobileHomeLienType MobileHomeWithRealProperty = new MobileHomeLienType("MobileHomeWithRealProperty", "PP Mobile Home With Real Property");

		private MobileHomeLienType(string databaseKey, string description)
		{
			Add(databaseKey, this);
			Description = description;
		}

		public string Description { get; }
	}
}
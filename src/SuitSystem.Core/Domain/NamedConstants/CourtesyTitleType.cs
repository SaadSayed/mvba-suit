using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class CourtesyTitleType : NamedConstant<CourtesyTitleType>
	{
		public static readonly CourtesyTitleType Mr = new CourtesyTitleType("Mr.", "Mr.");
		public static readonly CourtesyTitleType Mrs = new CourtesyTitleType("Mrs.", "Mrs.");
		public static readonly CourtesyTitleType Ms = new CourtesyTitleType("Ms.", "Ms.");

		private CourtesyTitleType(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
	}
}
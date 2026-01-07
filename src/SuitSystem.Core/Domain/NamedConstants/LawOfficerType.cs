using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class LawOfficerType : NamedConstant<LawOfficerType>
	{
		[DefaultKey]
		public static readonly LawOfficerType Constable = new LawOfficerType("constable", "Constable", 2);
		public static readonly LawOfficerType Sheriff = new LawOfficerType("sheriff", "Sheriff", 1);

		private LawOfficerType(string key, string description, int displayOrderNumber)
		{
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Add(key, this);
		}

		public string Description { get; }
		public int DisplayOrderNumber { get; }
	}
}
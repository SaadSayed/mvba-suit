using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class AlternateNameType : NamedConstant<AlternateNameType>
	{
		public static readonly AlternateNameType AKA = new AlternateNameType("aka", "aka");
		public static readonly AlternateNameType FKA = new AlternateNameType("fka", "fka");

		private AlternateNameType(string description, string parseKey)
		{
			Description = description;
			ParseKey = parseKey;
			Add(parseKey, this);
		}

		public string Description { get; }
		public string ParseKey { get; }
	}

	public class AlternateBusinessNameType : NamedConstant<AlternateBusinessNameType>
	{
		public static readonly AlternateBusinessNameType DBA = new AlternateBusinessNameType("dba", "dba");
		public static readonly AlternateBusinessNameType FDBA = new AlternateBusinessNameType("fdba", "fdba");

		private AlternateBusinessNameType(string description, string parseKey)
		{
			Description = description;
			ParseKey = parseKey;
			Add(parseKey, this);
		}

		public string Description { get; }
		public string ParseKey { get; }
	}
}
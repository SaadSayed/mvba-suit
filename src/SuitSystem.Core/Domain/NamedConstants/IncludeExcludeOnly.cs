using System.Linq;

using MvbaCore;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Domain.NamedConstants
{
    [ExportTsEnum]
    public enum Option_IncludeExcludeOnly
    {
        Exclude = 0,
        Include = 1,
        Only = 2
    }

    public class IncludeExcludeOnly : NamedConstant<IncludeExcludeOnly>
	{
		public static readonly IncludeExcludeOnly Include = new IncludeExcludeOnly("include", "Include", 1, Option_IncludeExcludeOnly.Include);
		[DefaultKey]
		public static readonly IncludeExcludeOnly Exclude = new IncludeExcludeOnly("exclude", "Exclude", 2, Option_IncludeExcludeOnly.Exclude);
		public static readonly IncludeExcludeOnly Only = new IncludeExcludeOnly("only", "Only", 3, Option_IncludeExcludeOnly.Only);

		private IncludeExcludeOnly(string key, string description, int displayOrderNumber, Option_IncludeExcludeOnly enumValue)
		{
			Add(key, this);
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			EnumValue = enumValue;
		}

		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
		public Option_IncludeExcludeOnly EnumValue { get; }

		public static Option_IncludeExcludeOnly GetFor(bool value)
		{
			switch (value)
			{
				case true:
					return Option_IncludeExcludeOnly.Include;
				default:
					return Option_IncludeExcludeOnly.Exclude;
			}
		}
		public static IncludeExcludeOnly GetFor(Option_IncludeExcludeOnly value)
		{
			return GetAll().First(x => x.EnumValue == value);
		}
		public static IncludeExcludeOnly GetFor(Option_IncludeExclude value)
		{
			return GetFor(value.ToString());
		}
	}
}
using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class CapacityType : NamedConstant<CapacityType>
	{
		public static readonly CapacityType Default = new CapacityType(
			"",
			"",
			"");
		public static readonly CapacityType NoPersonalLiability = new CapacityType(
			// ReSharper disable once StringLiteralTypo
			"nopersonalliablity",
			"No Personal Liability",
			"(No Personal Liability)");
		public static readonly CapacityType PersonalLiability = new CapacityType(
			// ReSharper disable once StringLiteralTypo
			"personalliablity",
			"Personal Liability",
			"(Personal Liability)");

		private CapacityType(string key, string description, string templateText)
		{
			Description = description;
			TemplateText = templateText;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
		public string TemplateText { get; }
	}
}
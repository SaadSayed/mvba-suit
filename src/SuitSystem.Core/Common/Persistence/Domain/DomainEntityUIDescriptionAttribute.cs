using System;

namespace SuitSystem.Core.Common.Persistence.Domain
{
	[AttributeUsage(AttributeTargets.Class)]
	public class DomainEntityUIDescriptionAttribute : Attribute
	{
		public DomainEntityUIDescriptionAttribute(string description)
		{
			Description = description;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }

		public override string ToString()
		{
			return Description;
		}
	}
}
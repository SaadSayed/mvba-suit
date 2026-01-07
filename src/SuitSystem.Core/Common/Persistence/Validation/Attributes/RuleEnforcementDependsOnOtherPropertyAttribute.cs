using System;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Persistence.Validation.Attributes
{
	/// <summary>
	///     Indicates a property that will be validated before this one.  If the property
	///     is valid then the rules on this property will be evaluated.  If the property is
	///     not valid then the rules on this property will be ignored.
	/// </summary>
	[AttributeUsage(AttributeTargets.Property)]
	[UsedImplicitly]
	public class RuleEnforcementDependsOnOtherPropertyAttribute : Attribute
	{
		public RuleEnforcementDependsOnOtherPropertyAttribute(string nameOfPropertyThatMustBeValidToEnforceThis)
		{
			NameOfPropertyThatMustBeValidToEnforceThis = nameOfPropertyThatMustBeValidToEnforceThis;
		}

		public string NameOfPropertyThatMustBeValidToEnforceThis { get; }
	}
}
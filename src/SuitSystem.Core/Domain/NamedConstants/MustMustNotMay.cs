using System;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Domain.NamedConstants
{

    [ExportTsEnum]
    public enum Option_MustMustNotMay
    {
        Must,
        MustNot,
        May
    }

    public class MustMustNotMay : NamedConstant<MustMustNotMay>
	{
		public static readonly MustMustNotMay Must = new MustMustNotMay("must", "Must", 1, (s, w) => s.MustOweIn = w.CurrentYear, (s, w) => s.MustOweTaxesBefore = w.CurrentYear, Option_MustMustNotMay.Must);
		public static readonly MustMustNotMay MustNot = new MustMustNotMay("mustnot", "Must not", 2, (s, w) => s.CannotOweIn = w.CurrentYear, (s, w) => s.CannotOweAnyTaxesBefore = w.CurrentYear, Option_MustMustNotMay.MustNot);
        [DefaultKey]
        public static readonly MustMustNotMay May = new MustMustNotMay("may", "May", 3, (s, w) => { }, (s, w) => { }, Option_MustMustNotMay.May);

		private MustMustNotMay(string key, string description, int displayOrderNumber, Action<SubstantialListQueryModel, IHaveCurrentAndPriorYearRequirements> setCurrentYearRequirement, Action<SubstantialListQueryModel, IHaveCurrentAndPriorYearRequirements> setPriorYearRequirement, Option_MustMustNotMay enumValue)
		{
			Add(key, this);
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			SetCurrentYearRequirement = setCurrentYearRequirement;
			SetPriorYearRequirement = setPriorYearRequirement;
            EnumValue = enumValue;
        }

		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
		public Action<SubstantialListQueryModel, IHaveCurrentAndPriorYearRequirements> SetCurrentYearRequirement { get; }
		public Action<SubstantialListQueryModel, IHaveCurrentAndPriorYearRequirements> SetPriorYearRequirement { get; }
        public Option_MustMustNotMay EnumValue { get; }

        public static MustMustNotMay GetFor(Option_MustMustNotMay option)
        {
            return GetAll().First(x => x.EnumValue == option);
        }
    }
}
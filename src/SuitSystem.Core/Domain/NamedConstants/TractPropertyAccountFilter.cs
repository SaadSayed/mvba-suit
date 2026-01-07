using System;
using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class TractPropertyAccountFilter : NamedConstant<TractPropertyAccountFilter>
	{
		[DefaultKey]
		public static readonly TractPropertyAccountFilter All = new TractPropertyAccountFilter("all", "All TractPropertyAccounts", x => x.TractPropertyAccounts);
		public static readonly TractPropertyAccountFilter Active = new TractPropertyAccountFilter("active", "Active TractPropertyAccounts",x => x.TractPropertyAccounts.Where(y=>!y.Inactive));

		private TractPropertyAccountFilter(string key, string description, Func<Tract,IEnumerable<TractPropertyAccount>> getFrom)
		{
			Description = description;
			GetFrom = getFrom;
			Add(key, this);
		}
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
		public Func<Tract, IEnumerable<TractPropertyAccount>> GetFrom { get; }
	}
}
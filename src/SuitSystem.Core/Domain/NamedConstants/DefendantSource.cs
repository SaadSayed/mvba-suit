using System;
using System.Collections.Generic;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class DefendantSource : NamedConstant<DefendantSource>
	{
		public static readonly DefendantSource ActiveDefendants = new DefendantSource(
			"SelectedWithFallBackToActiveDefendants",
			(selectedDefendants, @case) => @case.ActiveDefendants);
		public static readonly DefendantSource SelectedDefendants = new DefendantSource(
			"SelectedOnly",
			(selectedDefendants, @case) => selectedDefendants);

		private DefendantSource(string key, Func<IReadOnlyList<Defendant>, Case, IEnumerable<Defendant>> getDefendants)
		{
			Add(key, this);
			GetDefendants = getDefendants;
		}

		public Func<IReadOnlyList<Defendant>, Case, IEnumerable<Defendant>> GetDefendants { get; }
	}
}
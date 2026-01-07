using System;
using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class TractSource : NamedConstant<TractSource>
	{
		public static readonly TractSource ActiveTracts = new TractSource(
			"ActiveTracts",
			(selectedTracts, @case) => @case.ActiveTracts);
		public static readonly TractSource SelectedTracts = new TractSource(
			"SelectedTracts",
			(selectedTracts, @case) => selectedTracts);
		public static readonly TractSource SelectedTractsInCase = new TractSource(
			"SelectedTractsInCase",
			(selectedTracts, @case) =>
			{
				var selected = selectedTracts.Select(x => x.Id);
				return @case.Tracts.Where(x => selected.Contains(x.Id));
			});

		private TractSource(string key, Func<IReadOnlyList<Tract>, Case, IEnumerable<Tract>> getTracts)
		{
			Add(key, this);
			GetTracts = getTracts;
		}

		public Func<IReadOnlyList<Tract>, Case, IEnumerable<Tract>> GetTracts { get; }
	}
}
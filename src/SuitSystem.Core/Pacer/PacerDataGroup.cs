using System;
using System.Collections;
using System.Collections.Generic;

using JetBrains.Annotations;

namespace SuitSystem.Core.Pacer
{
	public class PacerDataGroup : IEnumerable<string>
	{
// ReSharper disable once InconsistentNaming
		private readonly IEnumerable<string> _lines;

		static PacerDataGroup()
		{
			Empty = new PacerDataGroup(Array.Empty<string>());
		}

		public PacerDataGroup(ICollection<string> lines)
		{
			Types = new HashSet<PacerDataGroupType>();
			Count = lines.Count;
			_lines = new List<string>(lines);
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public int Count { get; }

		public static PacerDataGroup Empty { get; }
		public bool IsIdentified => Types.Count > 0 && !Types.Contains(PacerDataGroupType.Unknown);
		[CanBeNull]
        public PacerDataGroup Next { get; set; }
		public PacerDataGroup Previous { get; set; }
		public HashSet<PacerDataGroupType> Types { get; }

		public IEnumerator<string> GetEnumerator()
		{
			return _lines.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public bool Any()
		{
			return Count > 0;
		}
	}
}
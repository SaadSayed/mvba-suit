using System.ComponentModel;

using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Paging
{
	public class GridPager
	{
		private ListSortDirection _sortDirection;

		public GridPager()
		{
		}

		public GridPager(string sortProperty, string sortDirection, [CanBeNull] string pageNumber, [CanBeNull] string maxRows)
			: this(
				sortProperty, ParseUtility.ParseSortDirection(sortDirection), ParseUtility.Parse(pageNumber),
				ParseUtility.Parse(maxRows))
		{
		}

		public GridPager(string sortProperty, ListSortDirection sortDirection, [CanBeNull] int? pageNumber,
			[CanBeNull] int? maxRows)
		{
			SortProperty = sortProperty;
			SortDirection = sortDirection;

			if (!(pageNumber is null) && !(maxRows is null))
			{
				FirstRow = (pageNumber - 1) * maxRows;
				MaxRows = maxRows;
			}
		}

		[CanBeNull]
		// ReSharper disable once MemberCanBePrivate.Global
		public int? FirstRow { get; }

		[CanBeNull]
		// ReSharper disable once MemberCanBePrivate.Global
		public int? MaxRows { get; }

		// ReSharper disable once MemberCanBePrivate.Global
		public ListSortDirection SortDirection
		{
			get => _sortDirection;
			set => _sortDirection = value;
		}

		[CanBeNull]
		public string SortDirectionText
		{
			set => _sortDirection = ParseUtility.ParseSortDirection(value);
		}

		[CanBeNull]
		// ReSharper disable once MemberCanBePrivate.Global
		public string SortProperty { get; set; }

		public static class BoundPropertyNames
		{
			public static string FirstRow
			{
				get { return Reflection.GetPropertyName((GridPager n) => n.FirstRow); }
			}

			public static string MaxRows
			{
				get { return Reflection.GetPropertyName((GridPager n) => n.MaxRows); }
			}

			public static string SortDirection
			{
				get { return Reflection.GetPropertyName((GridPager n) => n.SortDirection); }
			}

			public static string SortProperty
			{
				get { return Reflection.GetPropertyName((GridPager n) => n.SortProperty); }
			}
		}
	}
}
using System.ComponentModel;

namespace SuitSystem.Core.Common.Paging
{
	public abstract class PagedListBase
	{
		public int? PageNumber { set; private get; }

		public int? PageSize { set; private get; }

		protected GridPager Pager => new GridPager(SortProperty, SortDirection, PageNumber < 1 ? 1 : PageNumber, PageSize < 1 ? 5 : PageSize);

		public ListSortDirection SortDirection { set; private get; }
		public string SortProperty { set; private get; }
	}
}
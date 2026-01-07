using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Interfaces;

namespace SuitSystem.Core.Common.Paging
{
   
    public class PagedList<TReturn> : PagedListBase, IPagedList<TReturn>
	{
		[CanBeNull]
        private readonly Func<int> _countDelegate;
		private readonly Func<GridPager, IEnumerable<TReturn>> _getDelegate;

		public PagedList(Func<GridPager, IEnumerable<TReturn>> getDelegate, Func<int> countDelegate)
		{
			_getDelegate = getDelegate;
			_countDelegate = countDelegate;
		}

		public IEnumerable<TReturn> ToList()
		{
			return _getDelegate(Pager);
		}

		public int Total()
		{
			return _countDelegate?.Invoke() ?? 0;
		}
	}


    [UsedImplicitly]
	public class PagedList<TFilter, TReturn> : PagedListBase, IPagedList<TFilter, TReturn>
	{
		private readonly Func<TFilter, int> _countDelegate;
		private readonly Func<TFilter, GridPager, IEnumerable<TReturn>> _getDelegate;

		public PagedList(Func<TFilter, GridPager, IEnumerable<TReturn>> getDelegate, Func<TFilter, int> countDelegate)
		{
			_getDelegate = getDelegate;
			_countDelegate = countDelegate;
		}

		public IEnumerable<TReturn> ToList(TFilter filter)
		{
			return _getDelegate(filter, Pager);
		}

		public int Total(TFilter filter)
		{
			return _countDelegate(filter);
		}
	}

    
    [UsedImplicitly]
	public class PagedList<TFilter1, TFilter2, TReturn> : PagedListBase, IPagedList<TFilter1, TFilter2, TReturn>
	{
		private readonly Func<TFilter1, TFilter2, int> _countDelegate;
		private readonly Func<TFilter1, TFilter2, GridPager, IEnumerable<TReturn>> _getDelegate;

		public PagedList(Func<TFilter1, TFilter2, GridPager, IEnumerable<TReturn>> getDelegate,
			Func<TFilter1, TFilter2, int> countDelegate)
		{
			_getDelegate = getDelegate;
			_countDelegate = countDelegate;
		}

		public IEnumerable<TReturn> ToList(TFilter1 filter1, TFilter2 filter2)
		{
			return _getDelegate(filter1, filter2, Pager);
		}

		public int Total(TFilter1 filter1, TFilter2 filter2)
		{
			return _countDelegate(filter1, filter2);
		}
	}


    [UsedImplicitly]
	public class PagedList<TFilter1, TFilter2, TFilter3, TReturn> : PagedListBase,
		IPagedList<TFilter1, TFilter2, TFilter3, TReturn>
	{
		private readonly Func<TFilter1, TFilter2, TFilter3, int> _countDelegate;
		private readonly Func<TFilter1, TFilter2, TFilter3, GridPager, IEnumerable<TReturn>> _getDelegate;

		public PagedList(Func<TFilter1, TFilter2, TFilter3, GridPager, IEnumerable<TReturn>> getDelegate,
			Func<TFilter1, TFilter2, TFilter3, int> countDelegate)
		{
			_getDelegate = getDelegate;
			_countDelegate = countDelegate;
		}

		public IEnumerable<TReturn> ToList(TFilter1 filter1, TFilter2 filter2, TFilter3 filter3)
		{
			return _getDelegate(filter1, filter2, filter3, Pager);
		}

		public int Total(TFilter1 filter1, TFilter2 filter2, TFilter3 filter3)
		{
			return _countDelegate(filter1, filter2, filter3);
		}
	}
}
using System.Collections.Generic;
using System.ComponentModel;

using NUnit.Framework;
using NUnit.Framework.Legacy;

using Rhino.Mocks;
using Rhino.Mocks.Constraints;

using SuitSystem.Core.Common.Paging;

using Is = NUnit.Framework.Is;

namespace SuitSystem.Tests.Core.Common
{
	public class PagedListTest
	{
		public class Foo
		{
		}

		public interface IFooService
		{
			int CountAll();
			IEnumerable<Foo> Get(object o);
		}

		public class PagedListTestBase
		{
			protected IFooService FooService;

			[TearDown]
			public void AfterEachTest()
			{
				FooService.VerifyAllExpectations();
			}

			[SetUp]
			public void BeforeEachTest()
			{
				FooService = MockRepository.GenerateMock<IFooService>();
			}
		}

		[TestFixture]
		public class When_asked_for_the_StateList : PagedListTestBase
		{
			[Test][Retry(2)]
			public void Should_use_any_configured_properties()
			{
                // ReSharper disable once CollectionNeverUpdated.Local
                var list = new List<Foo>();

				const int pageNumber = 4;
				const int pageSize = 5;
				const string sortProperty = "James";
				const ListSortDirection sortDirection = ListSortDirection.Descending;
				const GridPager pager = null;
				FooService.Expect(x => x.Get(pager))
					.IgnoreArguments()
					.Constraints(Property.Value(GridPager.BoundPropertyNames.SortProperty, sortProperty) &&
					             Property.Value(GridPager.BoundPropertyNames.SortDirection, sortDirection) &&
					             Property.Value(GridPager.BoundPropertyNames.FirstRow, (pageNumber - 1) * pageSize) &&
					             Property.Value(GridPager.BoundPropertyNames.MaxRows, pageSize))
					.Return(list);

				var pagedList = new PagedList<Foo>(FooService.Get, null)
					{
						PageNumber = pageNumber,
						PageSize = pageSize,
						SortProperty = sortProperty,
						SortDirection = sortDirection
					};

				var result = pagedList.ToList();
                CollectionAssert.AreEquivalent(result, list);
			}

			[Test][Retry(2)]
			public void Should_use_the_get_function_passed_in_the_constructor()
			{
                // ReSharper disable once CollectionNeverUpdated.Local
                var list = new List<Foo>();
				FooService.Expect(x => x.Get(null)).IgnoreArguments().Return(list);

				var pagedList = new PagedList<Foo>(FooService.Get, null);

				var result = pagedList.ToList();
                CollectionAssert.AreEquivalent(result, list);
			}
		}

		[TestFixture]
		public class When_asked_for_the_Total : PagedListTestBase
		{
			[Test][Retry(2)]
			public void Should_use_the_count_function_passed_in_the_constructor()
			{
				const int count = 6;
				FooService.Expect(x => x.CountAll()).Return(count);

				var pagedList = new PagedList<Foo>(null, FooService.CountAll);

				var result = pagedList.Total();
                Assert.That(result, Is.EqualTo(count));
			}
		}
	}
}
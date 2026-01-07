using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Tests.Core.Xpertdoc.Extensions.Domain
{
	[UsedImplicitly]
	public class TractExtensionTests
	{
		[TestFixture]
		public class When_asked_for_AssociatedTractNumbers
		{
			private readonly List<Tract> _tracts = new List<Tract>
				{
					new Tract
						{
							DisplayOrderNumber = 1
						},
					new Tract
						{
							DisplayOrderNumber = 2
						},
					new Tract
						{
							DisplayOrderNumber = 3
						}
				};

			[Test][Retry(2)]
			public void Should_extract_a_list_of_TractNumbers_from_the_Tracts_list()
			{
				_tracts.GetSortedDisplayOrderNumbers().ShouldBeEqualTo(new List<int>
					{
						1,
						2,
						3
					});
			}
		}
	}
}
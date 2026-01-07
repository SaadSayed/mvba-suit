using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[UsedImplicitly]
	public class GetWorkingSetContainerTests
	{
		[TestFixture]
		public class When_asked_to_get_the_WorkingSetContainer : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_null_WorkingSetType__should_return_null()
			{
				var workingSetService = IoCUtility.GetInstance<GetWorkingSetContainer>();
				var result = workingSetService.Exec(null, 0);
				result.ShouldBeNull();
			}
		}
	}
}
using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	[TestFixture]
	public class TryGetBatchByKeyTests : IntegrationTestBase
	{
		[Test][Retry(2)]
		public void Given_the_batch_is_not_in_ravendb__Should_return_null()
		{
			var key = Guid.NewGuid().ToString();
			var mediator = IoCUtility.GetInstance<IMediator>();
			var result = mediator.TryGetBatch(key);
			result.ShouldBeNull();
		}

		[Test][Retry(2)]
		public void Given_the_batch_is_in_ravendb__Should_return_the_work_order()
		{
			var batch = new RavenBatch
			{
				Name = Guid.NewGuid().ToString()
			};
			var mediator = IoCUtility.GetInstance<IMediator>();
			IoCUtility.GetInstance<IRavenDbSaveService>().Save(batch);
			var result = mediator.TryGetBatch(batch.Id);
			result.ShouldNotBeNull();
		}
		
	}
}
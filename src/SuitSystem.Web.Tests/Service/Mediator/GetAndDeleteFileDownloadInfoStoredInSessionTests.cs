using System;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service.Mediator
{
	[UsedImplicitly]
	public class GetAndDeleteFileDownloadInfoStoredInSessionTests
	{
		[TestFixture]
		public class When_asked_to_handle : SubcutaneousIntegrationTestBase
		{
			private IMediator _mediator;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
				_mediator = IoCUtility.GetInstance<IMediator>();
			}

			[Test][Retry(2)]
			public void Given_the_requested_file_info_does_not_exist__should_return_null()
			{
				var key = Guid.NewGuid().ToString();
				var result = _mediator.GetAndDeleteFileDownloadInfoStoredInSession(key);
				result.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_requested_file_info_exists__should_remove_it_and_return_it()
			{
				var key = Guid.NewGuid().ToString();
				var fileDownloadInfo = new FileDownloadInfo("foo", "pdf", "bar");
				_mediator.Send(new AddEntryToSession.Request(key, fileDownloadInfo)).Wait();
				var check = _mediator.TryGetEntryFromSession<FileDownloadInfo>(key);
				check.ShouldBeEqualTo(fileDownloadInfo);

				var result = _mediator.GetAndDeleteFileDownloadInfoStoredInSession(key);
				result.ShouldBeEqualTo(fileDownloadInfo);
				var verifyDeleted = _mediator.TryGetEntryFromSession<FileDownloadInfo>(key);
				verifyDeleted.ShouldBeNull();
			}
		}
	}
}
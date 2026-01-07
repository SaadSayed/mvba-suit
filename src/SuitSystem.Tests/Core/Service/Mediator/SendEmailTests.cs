using System;

using MediatR;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.Service.Mediator
{
	public class SendEmailTests
	{
		[TestFixture]
		
		public class When_asked_to_send_email : IntegrationTestBase
		{
            [Test][Retry(2)]
            [Explicit]
            public void Should_be_able_to_send_email_via_Outlook_365()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();

				const string recipient = "wbinford@mvbalaw.com";
				const string subject = "Test message subject";
				var body = "Test message body " + Guid.NewGuid();

				var result = mediator.Send(new SendEmailAsync.Request(recipient,
					subject,
					body,
					NotificationSeverity.Info,
					null)).Result;

				if (!result.IsValid)
				{
					Assert.Fail("Email send failed");
				}
			}

            [Test][Retry(2)]
            [Explicit]
            public void Should_be_able_to_send_an_attachment()
			{
				var attachmentsPaths = new[]
				{
					@"C:\projects\mvba-suit\src\temp\eFileTexasCodeCache\Attorneys.json",
					@"C:\projects\mvba-suit\src\temp\eFileTexasCodeCache\AFJ v3 Corrections.docx"
				};

				// attachment must be in legal path

				var mediator = IoCUtility.GetInstance<IMediator>();

				const string recipient = "clinton.sheppard@mvbalaw.com";
				const string subject = "Test message subject";
				var body = "Test message body "+ Guid.NewGuid();

				var result = mediator.Send(new SendEmailAsync.Request(recipient,
					subject,
					body,
					NotificationSeverity.Info,
					null, attachmentsPaths)).Result;

				if (!result.IsValid)
				{
					Assert.Fail("Email send failed");
				}
			}
		}
	}
}
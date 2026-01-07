using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service
{
	[UsedImplicitly]
	public class CaseHistoryServiceTests
	{
		[TestFixture]
		public class When_asked_to_get_document_types_for_a_roll_up : SubcutaneousIntegrationTestBase
		{
			private Case _case;
			private List<EventListItemAngularModel> _caseEventModels;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();

				_case = new Case
				{
					Id = 1
				};
				_case.CaseHistory.Add(new CaseEvent
				{
					Id = 1,
					Document = DocumentType.Nonsuit,
					Event = SuitCaseEventType.DocumentCreated,
					EventDate = DateTime.Now,
					CreateDate = DateTime.Now,
					CreatedBy = new User
					{
						Id = 1,
						FirstName = "John",
						LastName = "Moore"
					}
				});
				_case.CaseHistory.Add(new CaseEvent
				{
					Id = 2,
					Document = DocumentType.Nonsuit,
					Event = SuitCaseEventType.CaseDismissed,
					EventDate = DateTime.Now,
					CreateDate = DateTime.Now,
					CreatedBy = new User
					{
						Id = 1,
						FirstName = "John",
						LastName = "Moore"
					}
				});
				_case.CaseHistory.Add(new CaseEvent
				{
					Id = 3,
					Document = DocumentType.Nonsuit,
					Event = SuitCaseEventType.DocumentCreated,
					EventDate = DateTime.Now,
					CreateDate = DateTime.Now.AddSeconds(1),
					CreatedBy = new User
					{
						Id = 1,
						FirstName = "John",
						LastName = "Moore"
					}
				});
			}

			[Test][Retry(2)]
			public void Should_return_document_created_events_for_the_specified_document()
			{
				Test.Given(_case)
					.When(Asked_to_get_roll_up_events)
					.Should(Return_roll_up_documents)
					.Verify();
			}

			private void Asked_to_get_roll_up_events()
			{
				_caseEventModels = IoCUtility.GetInstance<GetCaseHistoryEventModel>().GetRolledUpEvents(_case.CaseHistory[0]).ToList();
			}

			private void Return_roll_up_documents()
			{
				_caseEventModels.Count.ShouldBeEqualTo(2);
				_caseEventModels.Any(x => x.EventDescription == SuitCaseEventType.CaseDismissed.Description).ShouldBeFalse();
			}
		}
	}
}
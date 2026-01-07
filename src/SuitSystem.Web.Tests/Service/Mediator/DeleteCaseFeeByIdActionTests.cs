using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Service.Mediator
{
	[UsedImplicitly]
	public class DeleteCaseFeeByIdActionTests
	{
		[TestFixture]
		public class When_asked_to_delete_a_CaseFee : SubcutaneousIntegrationTestBase
		{
			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_mediator = IoCUtility.GetInstance<IMediator>();
				_case = new Case();
				var repository = IoCUtility.GetInstance<IRepository>();
				repository.Save(_case);
			}

			private Alert _result;
			private int _caseFeeId;
			private CaseFee _caseFeeToBeDeleted;
			private IMediator _mediator;
			private Case _case;

			private void A_valid_caseFee_id()
			{
				_caseFeeToBeDeleted = new CaseFee
				{
					Case = _case
				};
                var repository = IoCUtility.GetInstance<IRepository>();
				repository.Save(_caseFeeToBeDeleted);
                _caseFeeId = _caseFeeToBeDeleted.Id;
			}

            private void Deleting_a_caseFee()
			{
				_result = SubcutaneousCaseFeeControllerWrapper.Delete(_caseFeeId.ToString());
			}

			private void Return_success_message()
			{
				_result.AlertTypeShouldBeSuccess();
			}

			[Test][Retry(2)]
			public void Given_a_valid_CaseFee_id__should_delete_the_CaseFee_and_redirect_to_the_Case_details_page_with_a_success_message()
			{
				Test.Given(_mediator)
					.When(Deleting_a_caseFee)
					.With(A_valid_caseFee_id)
					.Should(Return_success_message)
					.Verify();
			}
		}
	}
}
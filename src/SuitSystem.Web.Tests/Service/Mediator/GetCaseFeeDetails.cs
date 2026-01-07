using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Service.Mediator
{
	[UsedImplicitly]
	public class GetCaseFeeDetails
	{
		[TestFixture]
		public class When_asked_to_get_CaseFee_details
		{
			[SetUp]
			public void BeforeEachTest()
			{
				var automocker = new RhinoAutoMocker<SuitSystem.Core.Web.Actions.Suit.GetCaseFeeDetailsAngular>();
				_controller = automocker.ClassUnderTest;
			}

			private SuitSystem.Core.Web.Actions.Suit.GetCaseFeeDetailsAngular.Request _request;
			private SuitSystem.Core.Web.Actions.Suit.GetCaseFeeDetailsAngular _controller;

			private void A_valid_caseFee_type()
			{
				_request = new SuitSystem.Core.Web.Actions.Suit.GetCaseFeeDetailsAngular.Request
				{
					CaseFeeType = SuitCaseFeeType.TitleResearchFee.Key
				};
			}

			private void An_invalid_caseFee_type()
			{
				_request = new SuitSystem.Core.Web.Actions.Suit.GetCaseFeeDetailsAngular.Request
				{
					CaseFeeType = null
				};
			}

			private void Getting_caseFee_details(SuitSystem.Core.Web.Actions.Suit.GetCaseFeeDetailsAngular controller)
			{
				JsonResult = SubcutaneousCaseFeeControllerWrapper.GetCaseFeeDetails(_request);
			}

			public CaseFeeDetailsRequest JsonResult { get; set; }

			private void Return_a_caseFeeModel_with_default_description()
			{
                JsonResult.Description.ShouldBeEqualTo(SuitCaseFeeType.TitleResearchFee.DefaultDescription);
			}

			private void Return_a_caseFeeModel_with_empty_default_description()
			{
                JsonResult.Description.ShouldBeEqualTo("");
			}

			private void Return_a_caseFeeModel_with_empty_payee()
			{
                JsonResult.Payee.ShouldBeEqualTo("");
			}

			private void Return_a_caseFeeModel_with_payee()
			{
                JsonResult.Payee.ShouldBeEqualTo(SuitCaseFeeType.TitleResearchFee.Payee);
			}

			[Test][Retry(2)]
			public void Given_a_valid_CaseFee_type__should_return_the_CaseFee_details_as_json()
			{
				Test.Given(_controller)
					.When(Getting_caseFee_details)
					.With(A_valid_caseFee_type)
					.Should(Return_a_caseFeeModel_with_default_description)
					.Should(Return_a_caseFeeModel_with_payee)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_invalid_CaseFee_type__should_return_an_empty_CaseFee_detail_model_as_json()
			{
				Test.Given(_controller)
					.When(Getting_caseFee_details)
					.With(An_invalid_caseFee_type)
					.Should(Return_a_caseFeeModel_with_empty_default_description)
					.Should(Return_a_caseFeeModel_with_empty_payee)
					.Verify();
			}
		}
	}
}
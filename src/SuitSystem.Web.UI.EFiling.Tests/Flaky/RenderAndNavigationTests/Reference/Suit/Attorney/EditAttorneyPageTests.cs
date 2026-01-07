using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.RenderAndNavigationTests.Reference.Suit.Attorney
{
	[UsedImplicitly]
	public class EditAttorneyPageTests
	{
		[TestFixture]
		public class When_asked_to_edit_an_Attorney : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private const string Attorney = "Mary Vaughn";

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				WithIsAdminPermission(true);
			}

			[Test][Retry(2)]
			public void Given_an_attorney_with_address__Should_display_their_address_as_a_string()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var attorney = mediator.GetAllAttorneys().FirstOrDefault(x => x.Name == Attorney);
				Assert.That(attorney, Is.Not.Null);
				var converter = IoCUtility.GetInstance<ConvertToAttorneyAngularModel>();
				// ReSharper disable once PossibleNullReferenceException
				var addressAsString = converter.Convert(attorney).AddressInString;
				addressAsString.ShouldNotBeNullOrEmpty();
				Start.OnHomePage()
					.Menu().Reference().Attorneys()
					.EditAttorney(attorney)
					.UiState(
						x => AttorneyEditPageWrapper.Controls.Address(x).ShouldContainText(addressAsString)
					);
			}

			[Test][Retry(2)]
			public void Given_an_attorney_with_email_address__Should_display_their_email_address_as_a_string()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var attorney = mediator.GetAllAttorneys().FirstOrDefault(x => x.Name == Attorney);
				Assert.That(attorney, Is.Not.Null);
				Start.OnHomePage()
					.Menu().Reference().Attorneys()
					.EditAttorney(attorney)
					.UiState(
						x => AttorneyEditPageWrapper.Controls.EmailAddress(x).ShouldContainText(attorney.EmailAddress)
					);
			}
		}
	}
}
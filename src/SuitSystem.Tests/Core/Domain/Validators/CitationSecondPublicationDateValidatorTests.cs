using System;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Validators;

namespace SuitSystem.Tests.Core.Domain.Validators
{
	[UsedImplicitly]
	internal class CitationSecondPublicationDateValidatorTests
	{
		[TestFixture]
		public class When_asked_to_validate_a_citation : IntegrationTestBase
		{
			private Citation _citation;
			private CitationSecondPublicationDateValidator _citationValidator;
			private Notification _notification;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_citationValidator = IoCUtility.GetInstance<CitationSecondPublicationDateValidator>();

				_citation = new Citation();
			}

			[Test][Retry(2)]
			public void Given_a_citation_with_null_second_publication_date()
			{
				Test.Given(_citationValidator)
					.When(Asked_to_validate)
					.Should(Not_return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_citation_with_second_publication_date_year_greater_than_1939()
			{
				Test.Given(_citationValidator)
					.When(Asked_to_validate)
					.With(Citation_with_second_publication_date_year_greater_than_1939)
					.Should(Not_return_an_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_citation_with_second_publication_date_year_less_than_1939()
			{
				Test.Given(_citationValidator)
					.When(Asked_to_validate)
					.With(Citation_with_second_publication_date_year_less_than_1939)
					.Should(SecondPublication_an_error_notification)
					.Verify();
			}

			private void Asked_to_validate()
			{
				_notification = _citationValidator.Validate(_citation);
			}

			private void Citation_with_second_publication_date_year_greater_than_1939()
			{
				_citation.SecondPublicationDate = new DateTime(1939, 2, 1);
			}

			private void Citation_with_second_publication_date_year_less_than_1939()
			{
				_citation.SecondPublicationDate = new DateTime(1938, 2, 1);
			}

			private void Not_return_an_error_notification()
			{
				_notification.IsValid.ShouldBeTrue();
			}

			private void SecondPublication_an_error_notification()
			{
				_notification.IsValid.ShouldBeFalse();
			}
		}
	}
}
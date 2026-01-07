using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class LegalDocumentTests
	{
		[TestFixture]
		public class When_asked_if_a_legal_document_should_be_displayed
		{
			[Test][Retry(2)]
			public void Given_the_legal_document_is_set_for__suits__and_we_do_not_have_a_suit__should_return_false()
			{
				var legalDocument = new LegalDocument
				                    {
					                    IsSuitCaseType = true
				                    };

				var result = legalDocument.ShouldBeDisplayed(false, false);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_legal_document_is_set_for__suits__and_we_have_a_suit__should_return_true()
			{
				var legalDocument = new LegalDocument
				                    {
					                    IsSuitCaseType = true
				                    };

				var result = legalDocument.ShouldBeDisplayed(true, false);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_legal_document_is_set_for__suits_and_tax_warrants__and_we_have_a_suit__should_return_true()
			{
				var legalDocument = new LegalDocument
				                    {
					                    IsSuitCaseType = true,
					                    IsTaxWarrantCaseType = true
				                    };

				var result = legalDocument.ShouldBeDisplayed(true, false);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_legal_document_is_set_for__suits_and_tax_warrants__and_we_have_a_tax_warrant__should_return_true()
			{
				var legalDocument = new LegalDocument
				                    {
					                    IsSuitCaseType = true,
					                    IsTaxWarrantCaseType = true
				                    };

				var result = legalDocument.ShouldBeDisplayed(false, true);
				result.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_the_legal_document_is_set_for__tax_warrants__and_we_do_not_have_a_tax_warrant__should_return_false()
			{
				var legalDocument = new LegalDocument
				                    {
					                    IsTaxWarrantCaseType = true
				                    };

				var result = legalDocument.ShouldBeDisplayed(false, false);
				result.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_legal_document_is_set_for__tax_warrants__and_we_have_a_tax_warrant__should_return_true()
			{
				var legalDocument = new LegalDocument
				                    {
					                    IsTaxWarrantCaseType = true
				                    };

				var result = legalDocument.ShouldBeDisplayed(false, true);
				result.ShouldBeTrue();
			}
		}
	}
}
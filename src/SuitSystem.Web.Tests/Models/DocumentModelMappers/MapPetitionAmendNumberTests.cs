using System;
using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.DocumentModelMappers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Web.Tests.Models.DocumentModelMappers
{
	[UsedImplicitly]
	public class MapPetitionAmendNumberTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			
			[Test][Retry(2)]
			public void Given_multiple_amend_numbers__Should_transfer_them_in_order()
			{
				var source = new NewCaseDocumentModel
				{
					PetitionAmendNumbers = new List<int>{ 3, 5 }
				};
				var templateData = new TemplateData();
				MapPetitionAmendNumber.Map(source, templateData);
				templateData.PetitionAmendNumbers.ShouldContainAllInOrder(new []{3, 5});
			}

			[Test][Retry(2)]
			public void Given_multiple_amend_numbers_with_at_least_one_negative_value__Should_transfer_them_in_order_and_replace_negative_values_with_zero()
			{
				var source = new NewCaseDocumentModel
				{
					PetitionAmendNumbers = new List<int>{ 3, -5 }
				};
				var templateData = new TemplateData();
				MapPetitionAmendNumber.Map(source, templateData);
				templateData.PetitionAmendNumbers.ShouldContainAllInOrder(new []{3, 0});
			}

			[Test][Retry(2)]
			public void Given_1_amend_number_and_case_has_a_file_date__Should_use_1_for_the_amend_number()
			{
				var source = new NewCaseDocumentModel
				             {
					             PetitionAmendNumber = 1,
					             FileDate = new DateTime(2013, 5, 20)
				             };
				var templateData = new TemplateData();
				MapPetitionAmendNumber.Map(source, templateData);
				templateData.PetitionAmendNumber.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_1_amend_number_and_case_has_no_file_date__Should_use_1_for_the_amend_number()
			{
				var source = new NewCaseDocumentModel
				             {
					             PetitionAmendNumber = 1,
					             FileDate = null
				             };
				var templateData = new TemplateData();
				MapPetitionAmendNumber.Map(source, templateData);
				templateData.PetitionAmendNumber.ShouldBeEqualTo(1);
			}

			[Test][Retry(2)]
			public void Given_2_amend_number__Should_use_2_for_the_amend_number()
			{
				var source = new NewCaseDocumentModel
				             {
					             PetitionAmendNumber = 2
				             };
				var templateData = new TemplateData();
				MapPetitionAmendNumber.Map(source, templateData);
				templateData.PetitionAmendNumber.ShouldBeEqualTo(2);
			}

			[Test][Retry(2)]
			public void Given_a_negative_amend_number__Should_use_zero_for_the_amend_number()
			{
				var source = new NewCaseDocumentModel
				             {
					             PetitionAmendNumber = -1
				             };
				var templateData = new TemplateData();
				MapPetitionAmendNumber.Map(source, templateData);
				templateData.PetitionAmendNumber.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_zero_amend_number_and_case_has_a_file_date__Should_use_zero_for_the_amend_number()
			{
				var source = new NewCaseDocumentModel
				             {
					             PetitionAmendNumber = 0,
					             FileDate = new DateTime(2013, 5, 20)
				             };
				var templateData = new TemplateData();
				MapPetitionAmendNumber.Map(source, templateData);
				templateData.PetitionAmendNumber.ShouldBeEqualTo(0);
			}

			[Test][Retry(2)]
			public void Given_zero_amend_number_and_case_has_no_file_date__Should_use_zero_for_the_amend_number()
			{
				var source = new NewCaseDocumentModel
				             {
					             PetitionAmendNumber = 0,
					             FileDate = null
				             };
				var templateData = new TemplateData();
				MapPetitionAmendNumber.Map(source, templateData);
				templateData.PetitionAmendNumber.ShouldBeEqualTo(0);
			}
		}
	}
}
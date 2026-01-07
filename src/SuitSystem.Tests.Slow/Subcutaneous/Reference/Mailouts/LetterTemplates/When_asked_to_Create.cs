using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.LetterTemplates
{
    [TestFixture]
    public class When_asked_to_Create : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_minimum_required_fields__should_be_able_to_save()
        {
            var original = Common.NewLetterTemplate();
            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.Id.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created__should_receive_ControlNumber_as_Id_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.Id.ShouldNotBeNull();
            savedModel.Id.ShouldNotBeEmpty();
            savedModel.Id.ShouldNotContain("/"); // NOT ravendb id
            savedModel.Id.ShouldNotContain(nameof(RavenLetterTemplate)); // NOT ravendb id
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_Name_value__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.Name.ShouldBeEqualTo(original.Name);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_Name_value_that_is_too_long__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.Name = "x".PadRight(100 + 1);
            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_Description_value__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.Description = Guid.NewGuid().ToString();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.Description.ShouldBeEqualTo(original.Description);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_RenkimLetterCode_value__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.RenkimLetterCode = Guid.NewGuid().ToString();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.RenkimLetterCode.ShouldBeEqualTo(original.RenkimLetterCode);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_MaxAccounts_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new[] { 1, 2, 3, 4, 5 })
            {
                var original = Common.NewLetterTemplate();
                original.MaxAccounts = value.ToString();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.MaxAccounts.ShouldBeEqualTo(original.MaxAccounts ?? "");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_TaxYearFilterType_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in TaxYearFilterType.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearFilterType = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.TaxYearFilterType.Key.ShouldBeEqualTo(original.TaxYearFilterType);
                var taxYearFilterType = TaxYearFilterType.GetFor(original.TaxYearFilterType);
                savedModel.TaxYearFilterType.Description.ShouldBeEqualTo(taxYearFilterType.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_TaxYearFilterType_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.TaxYearFilterType = Guid.NewGuid().ToString();

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_valid_PropertyTypes__should_receive_that_value_on_the_Create_result_model()
        {
            var options = PropertyAccountType.GetAll().Select(x => x.Key).ToArray();
            var random = new Random();
            for (var i = 1; i < options.Length + 1; i++)
            {
                var original = Common.NewLetterTemplate();
                original.PropertyTypes = Enumerable.Range(0, i)
                    .Select(x => options[random.Next(options.Length)])
                    .Distinct()
                    .ToArray();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.PropertyTypes.ShouldNotBeNull();
                savedModel.PropertyTypes.Select(x=>x.Key).ToList().ShouldContainAll(original.PropertyTypes);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_invalid_PropertyTypes__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.PropertyTypes = new[]{Guid.NewGuid().ToString()};

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_Holds_value__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            Debug.Assert(!(original.Holds is null), "original.Holds != null");
            original.Holds.Count.ShouldBeEqualTo(1);
            var copyOfOriginalHolds = original.Holds.ToList();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.Holds.ShouldContainAll(copyOfOriginalHolds);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_Holds_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.Holds = new[] { Guid.NewGuid().ToString() };

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_TaxYearBegin_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearBegin = value?.ToString();
                original.TaxYearEnd = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.TaxYearBegin.ShouldBeEqualTo(original.TaxYearBegin??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_TaxYearBegin_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearBegin = value.ToString();
                original.TaxYearEnd = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_TaxYearEnd_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearEnd = value?.ToString();
                original.TaxYearBegin = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.TaxYearEnd.ShouldBeEqualTo(original.TaxYearEnd??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_TaxYearEnd_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearEnd = value.ToString();
                original.TaxYearBegin = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_TaxYearEnd_value_lower_than_the_TaxYearBegin_value__should_receive_an_error()
        {
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearBegin = "2005";
                original.TaxYearEnd = "2004";

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_CantHaveTaxesBefore_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.CannotHaveTaxesBefore = value?.ToString();
                original.CannotHaveTaxesAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.CannotHaveTaxesBefore.ShouldBeEqualTo(original.CannotHaveTaxesBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_CantHaveTaxesBefore_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.CannotHaveTaxesBefore = value.ToString();
                original.CannotHaveTaxesAfter = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_CantHaveTaxesAfter_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.CannotHaveTaxesBefore = null;
                var sentValue = value?.ToString();
                original.CannotHaveTaxesAfter = sentValue;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.CannotHaveTaxesAfter.ShouldBeEqualTo(sentValue??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_CantHaveTaxesAfter_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.CannotHaveTaxesAfter = value.ToString();
                original.CannotHaveTaxesBefore = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_CannotHaveTaxesAfter_value_lower_than_the_CannotHaveTaxesBefore_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.CannotHaveTaxesBefore = "2005";
            original.CannotHaveTaxesAfter = "2004";

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_MostRecentTaxesAfter_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.MostRecentTaxesAfter = value?.ToString();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.MostRecentTaxesAfter.ShouldBeEqualTo(original.MostRecentTaxesAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_MostRecentTaxesAfter_value__should_receive_an_error()
        {
            foreach (var value in new [] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.MostRecentTaxesAfter = value.ToString();

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
            }
        }
        
        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_RealTaxBefore_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.RealTaxBefore = value?.ToString();
                original.RealTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.RealTaxBefore.ShouldBeEqualTo(original.RealTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_RealTaxBefore_value__should_receive_an_error()
        {
            foreach (var value in new [] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.RealTaxBefore = value.ToString();
                original.RealTaxAfter = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_RealTaxAfter_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.RealTaxAfter = value?.ToString();
                original.RealTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.RealTaxAfter.ShouldBeEqualTo(original.RealTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_RealTaxAfter_value__should_receive_an_error()
        {
            foreach (var value in new [] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.RealTaxAfter = value.ToString();
                original.RealTaxBefore = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
            }
        }
        
        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_RealTaxAfter_value_lower_than_the_RealTaxBefore_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.RealTaxBefore = "2005";
            original.RealTaxAfter = "2004";

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_PersonalTaxBefore_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.PersonalTaxBefore = value?.ToString();
                original.PersonalTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.PersonalTaxBefore.ShouldBeEqualTo(original.PersonalTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_PersonalTaxBefore_value__should_receive_an_error()
        {
            foreach (var value in new [] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.PersonalTaxBefore = value.ToString();
                original.PersonalTaxAfter = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_PersonalTaxAfter_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.PersonalTaxAfter = value?.ToString();
                original.PersonalTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.PersonalTaxAfter.ShouldBeEqualTo(original.PersonalTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_PersonalTaxAfter_value__should_receive_an_error()
        {
            foreach (var value in new [] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.PersonalTaxAfter = value.ToString();
                original.PersonalTaxBefore = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_PersonalTaxAfter_value_lower_than_the_PersonalTaxBefore_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.PersonalTaxBefore = "2005";
            original.PersonalTaxAfter = "2004";

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_OilTaxBefore_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OilTaxBefore = value?.ToString();
                original.OilTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.OilTaxBefore.ShouldBeEqualTo(original.OilTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_OilTaxBefore_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.OilTaxBefore = value.ToString();
                original.OilTaxAfter = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_OilTaxAfter_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OilTaxAfter = value?.ToString();
                original.OilTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.OilTaxAfter.ShouldBeEqualTo(original.OilTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_OilTaxAfter_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.OilTaxAfter = value.ToString();
                original.OilTaxBefore = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_OilTaxAfter_value_lower_than_the_OilTaxBefore_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.OilTaxBefore = "2005";
            original.OilTaxAfter = "2004";

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_MobileHomeTaxBefore_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.MobileHomeTaxBefore = value?.ToString();
                original.MobileHomeTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.MobileHomeTaxBefore.ShouldBeEqualTo(original.MobileHomeTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_MobileHomeTaxBefore_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.MobileHomeTaxBefore = value.ToString();
                original.MobileHomeTaxAfter = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_MobileHomeTaxAfter_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.MobileHomeTaxAfter = value?.ToString();
                original.MobileHomeTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.MobileHomeTaxAfter.ShouldBeEqualTo(original.MobileHomeTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_MobileHomeTaxAfter_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.MobileHomeTaxAfter = value.ToString();
                original.MobileHomeTaxBefore = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_MobileHomeTaxAfter_value_lower_than_the_MobileHomeTaxBefore_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.MobileHomeTaxBefore = "2005";
            original.MobileHomeTaxAfter = "2004";

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_OtherTaxBefore_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OtherTaxBefore = value?.ToString();
                original.OtherTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.OtherTaxBefore.ShouldBeEqualTo(original.OtherTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_OtherTaxBefore_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.OtherTaxBefore = value.ToString();
                original.OtherTaxAfter = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_OtherTaxAfter_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OtherTaxAfter = value?.ToString();
                original.OtherTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.OtherTaxAfter.ShouldBeEqualTo(original.OtherTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_OtherTaxAfter_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.OtherTaxAfter = value.ToString();
                original.OtherTaxBefore = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_OtherTaxAfter_value_lower_than_the_OtherTaxBefore_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.OtherTaxBefore = "2005";
            original.OtherTaxAfter = "2004";

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }
        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_UnknownTaxBefore_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.UnknownTaxBefore = value?.ToString();
                original.UnknownTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.UnknownTaxBefore.ShouldBeEqualTo(original.UnknownTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_UnknownTaxBefore_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.UnknownTaxBefore = value.ToString();
                original.UnknownTaxAfter = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_UnknownTaxAfter_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.UnknownTaxAfter = value?.ToString();
                original.UnknownTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.UnknownTaxAfter.ShouldBeEqualTo(original.UnknownTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_UnknownTaxAfter_value__should_receive_an_error()
        {
            foreach (var value in new[] { SuitSystem.Core.Constants.Years.MinDateYear - 1, SuitSystem.Core.Constants.Years.MaxDateYear + 1 })
            {
                var original = Common.NewLetterTemplate();
                original.UnknownTaxAfter = value.ToString();
                original.UnknownTaxBefore = null;

                SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_UnknownTaxAfter_value_lower_than_the_UnknownTaxBefore_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.UnknownTaxBefore = "2005";
            original.UnknownTaxAfter = "2004";

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_ActiveSuits_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.ActiveSuits = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.ActiveSuits.Key.ShouldBeEqualTo(original.ActiveSuits);
                savedModel.ActiveSuits.Description.ShouldBeEqualTo(value.Description);
            }
        }
        
        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_ActiveSuits_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.ActiveSuits = Guid.NewGuid().ToString();

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_Judgments_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.Judgments = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.Judgments.Key.ShouldBeEqualTo(original.Judgments);
                savedModel.Judgments.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_Judgments_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.Judgments = Guid.NewGuid().ToString();

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_HalfPayInclude_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.HalfPayInclude = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.HalfPayInclude.Key.ShouldBeEqualTo(original.HalfPayInclude);
                savedModel.HalfPayInclude.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_HalfPayInclude_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.HalfPayInclude = Guid.NewGuid().ToString();

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_QuarterPayInclude_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.QuarterPayInclude = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.QuarterPayInclude.Key.ShouldBeEqualTo(original.QuarterPayInclude);
                savedModel.QuarterPayInclude.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_QuarterPayInclude_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.QuarterPayInclude = Guid.NewGuid().ToString();

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_HalfPayType_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in AccountsOrTaxRecords.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.HalfPayType = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.HalfPayType.Key.ShouldBeEqualTo(original.HalfPayType);
                savedModel.HalfPayType.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_HalfPayType_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.HalfPayType = Guid.NewGuid().ToString();

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_QuarterPayType_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in AccountsOrTaxRecords.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.QuarterPayType = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.QuarterPayType.Key.ShouldBeEqualTo(original.QuarterPayType);
                savedModel.QuarterPayType.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_QuarterPayType_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.QuarterPayType = Guid.NewGuid().ToString();

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_IncludeBankruptcyAccounts_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.IncludeBankruptcyAccounts = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.IncludeBankruptcyAccounts.ShouldBeEqualTo(original.IncludeBankruptcyAccounts);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_NonDelinquentTaxRecords_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.NonDelinquentTaxRecords = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.NonDelinquentTaxRecords.ShouldBeEqualTo(original.NonDelinquentTaxRecords);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_NotSubjectToAttorneyFees_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.NotSubjectToAttorneyFees = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.NotSubjectToAttorneyFees.ShouldBeEqualTo(original.NotSubjectToAttorneyFees);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_SpecificYearSelection_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.SpecificYearSelection = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.SpecificYearSelection.ShouldBeEqualTo(original.SpecificYearSelection);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_PriorYearRequirement_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in MustMustNotMay.GetAll().Concat(new MustMustNotMay[] { null }))
            {
                var original = Common.NewLetterTemplate();
                original.PriorYearRequirement = value?.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.PriorYearRequirement.Key.ShouldBeEqualTo(original.PriorYearRequirement ?? MustMustNotMay.GetDefault().Key);
                savedModel.PriorYearRequirement.Description.ShouldBeEqualTo((value ?? MustMustNotMay.GetDefault()).Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_CurrentYearRequirement_value__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in MustMustNotMay.GetAll().Concat(new MustMustNotMay[] { null }))
            {
                var original = Common.NewLetterTemplate();
                original.CurrentYearRequirement = value?.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.CurrentYearRequirement.Key.ShouldBeEqualTo(original.CurrentYearRequirement ?? MustMustNotMay.GetDefault().Key);
                savedModel.CurrentYearRequirement.Description.ShouldBeEqualTo((value ?? MustMustNotMay.GetDefault()).Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_an_invalid_CurrentYearRequirement_value__should_receive_an_error()
        {
            var original = Common.NewLetterTemplate();
            original.CurrentYearRequirement = Guid.NewGuid().ToString();

            SubcutaneousLetterTemplatesControllerWrapper.Create(original, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            foreach (var value in MustMustNotMay.GetAll().Concat(new MustMustNotMay[] { null }))
            {
                var original = Common.NewLetterTemplate();
                original.CurrentYearRequirement = value?.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.IsActive.ShouldBeTrue();
            }
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DisplayOrderNumber()
        {
            foreach (var value in MustMustNotMay.GetAll().Concat(new MustMustNotMay[] { null }))
            {
                var original = Common.NewLetterTemplate();
                original.CurrentYearRequirement = value?.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.DisplayOrderNumber.ShouldBeGreaterThan(0);
            }
        }

        [Test][Retry(2)]
        public void Should_set_DisplayOrderNumber_to_be_less_than_lowest_inactive_LetterTemplate_DisplayOrderNumber()
        {
            var originalSavedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(Common.NewLetterTemplate());
            SubcutaneousLetterTemplatesControllerWrapper.SetIsActive(originalSavedModel.Id, false);

            var originalModel = SubcutaneousLetterTemplatesControllerWrapper.Get(originalSavedModel.Id);
            originalModel.DisplayOrderNumber.ShouldBeGreaterThan(0);
            originalModel.IsActive.ShouldBeFalse();

            var newSavedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(Common.NewLetterTemplate());
            // original's id should have changed
            originalSavedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(originalSavedModel.Id);
            newSavedModel.DisplayOrderNumber.ShouldBeLessThan(originalSavedModel.DisplayOrderNumber);
        }

        [Test][Retry(2)]
        public void Should_set_DisplayOrderNumber_to_be_higher_than_highest_active_LetterTemplate_DisplayOrderNumber()
        {
            var originalSavedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(Common.NewLetterTemplate());
            SubcutaneousLetterTemplatesControllerWrapper.SetIsActive(originalSavedModel.Id, true);

            var originalModel = SubcutaneousLetterTemplatesControllerWrapper.Get(originalSavedModel.Id);
            originalModel.DisplayOrderNumber.ShouldBeGreaterThan(0);

            var newSavedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(Common.NewLetterTemplate());

            // original's id should have changed
            originalSavedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(originalSavedModel.Id);
            newSavedModel.DisplayOrderNumber.ShouldBeGreaterThan(originalSavedModel.DisplayOrderNumber);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_valid_TaxCodeYear__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.TaxCodeYear = value?.ToString();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.TaxCodeYear.ShouldBeEqualTo(original.TaxCodeYear??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_valid_TaxCodeDate__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.TaxCodeDate = new DateTime(2024, 12, 3).ToIso8601String();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.TaxCodeDate.ShouldBeEqualTo(original.TaxCodeDate);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_valid_DeadlineDate_and_CalculateDeadlineDate_is_false__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.DeadlineDate = new DateTime(2024, 12, 3).ToIso8601String();
            original.CalculateDeadlineDate = false;

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.DeadlineDate.ShouldBeEqualTo(original.DeadlineDate);
            savedModel.CalculateDeadlineDate.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_CalculateDeadlineDate_set_to_true__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.DeadlineDate = new DateTime(2024, 12, 3).ToIso8601String();
            original.CalculateDeadlineDate = true;

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.DeadlineDate.ShouldBeEqualTo("");
            savedModel.CalculateDeadlineDate.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_IncludeSpanish_set_to_false__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.IncludeSpanish = false;

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.IncludeSpanish.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_IncludeSpanish_set_to_true__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.IncludeSpanish = true;

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.IncludeSpanish.ShouldBeTrue();
        }
    }
}
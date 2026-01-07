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
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_letter_template_is_created__should_receive_ControlNumber_as_Id_on_the_Get_result_model()
        {
            var original = Common.NewLetterTemplate();
            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

            fetchedModel.Id.ShouldNotBeNull();
            fetchedModel.Id.ShouldNotBeEmpty();
            fetchedModel.Id.ShouldNotContain("/"); // NOT ravendb id
            fetchedModel.Id.ShouldNotContain(nameof(RavenLetterTemplate)); // NOT ravendb id
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_Name_value__should_receive_that_value_on_the_Get_result_model()
        {
            var original = Common.NewLetterTemplate();
            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

            fetchedModel.Name.ShouldBeEqualTo(original.Name);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_Description_value__should_receive_that_value_on_the_Get_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.Description = Guid.NewGuid().ToString();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

            fetchedModel.Description.ShouldBeEqualTo(original.Description);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_RenkimLetterCode_value__should_receive_that_value_on_the_Get_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.RenkimLetterCode = Guid.NewGuid().ToString().Substring(0, 1);

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

            fetchedModel.RenkimLetterCode.ShouldBeEqualTo(original.RenkimLetterCode);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_MaxAccounts_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new[] { 1, 2, 3, 4, 5 })
            {
                var original = Common.NewLetterTemplate();
                original.MaxAccounts = value.ToString();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.MaxAccounts.ShouldBeEqualTo(original.MaxAccounts);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_TaxYearFilterType_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in TaxYearFilterType.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearFilterType = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.TaxYearFilterType.Key.ShouldBeEqualTo(original.TaxYearFilterType);
                fetchedModel.TaxYearFilterType.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_PropertyTypes_value__should_receive_that_value_on_the_Get_result_model()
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
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);
                fetchedModel.PropertyTypes.ShouldNotBeNull();
                fetchedModel.PropertyTypes.Select(x=>x.Key).ToList().ShouldContainAll(original.PropertyTypes);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_Holds_value__should_receive_that_value_on_the_Get_result_model()
        {
            var original = Common.NewLetterTemplate();
            Debug.Assert(!(original.Holds is null), "original.Holds != null");
            original.Holds.Count.ShouldBeEqualTo(1);
            var copyOfOriginalHolds = original.Holds.ToList();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original); 
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

            fetchedModel.Holds.ShouldContainAll(copyOfOriginalHolds);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_TaxYearBegin_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearBegin = value?.ToString();
                original.TaxYearEnd = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.TaxYearBegin.ShouldBeEqualTo(original.TaxYearBegin??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_TaxYearEnd_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearEnd = value?.ToString();
                original.TaxYearBegin = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.TaxYearEnd.ShouldBeEqualTo(original.TaxYearEnd??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_CantHaveTaxesBefore_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.CannotHaveTaxesBefore = value?.ToString();
                original.CannotHaveTaxesAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.CannotHaveTaxesBefore.ShouldBeEqualTo(original.CannotHaveTaxesBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_CantHaveTaxesAfter_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.CannotHaveTaxesAfter = value?.ToString();
                original.CannotHaveTaxesBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.CannotHaveTaxesAfter.ShouldBeEqualTo(original.CannotHaveTaxesAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_MostRecentTaxesAfter_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.MostRecentTaxesAfter = value?.ToString();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.MostRecentTaxesAfter.ShouldBeEqualTo(original.MostRecentTaxesAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_RealTaxBefore_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.RealTaxBefore = value?.ToString();
                original.RealTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.RealTaxBefore.ShouldBeEqualTo(original.RealTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_RealTaxAfter_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.RealTaxAfter = value?.ToString();
                original.RealTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.RealTaxAfter.ShouldBeEqualTo(original.RealTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_PersonalTaxBefore_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.PersonalTaxBefore = value?.ToString();
                original.PersonalTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.PersonalTaxBefore.ShouldBeEqualTo(original.PersonalTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_PersonalTaxAfter_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.PersonalTaxAfter = value?.ToString();
                original.PersonalTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.PersonalTaxAfter.ShouldBeEqualTo(original.PersonalTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_OilTaxBefore_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OilTaxBefore = value?.ToString();
                original.OilTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.OilTaxBefore.ShouldBeEqualTo(original.OilTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_OilTaxAfter_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OilTaxAfter = value?.ToString();
                original.OilTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.OilTaxAfter.ShouldBeEqualTo(original.OilTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_MobileHomeTaxBefore_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.MobileHomeTaxBefore = value?.ToString();
                original.MobileHomeTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.MobileHomeTaxBefore.ShouldBeEqualTo(original.MobileHomeTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_MobileHomeTaxAfter_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.MobileHomeTaxAfter = value?.ToString();
                original.MobileHomeTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.MobileHomeTaxAfter.ShouldBeEqualTo(original.MobileHomeTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_OtherTaxBefore_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OtherTaxBefore = value?.ToString();
                original.OtherTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.OtherTaxBefore.ShouldBeEqualTo(original.OtherTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_OtherTaxAfter_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OtherTaxAfter = value?.ToString();
                original.OtherTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.OtherTaxAfter.ShouldBeEqualTo(original.OtherTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_UnknownTaxBefore_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.UnknownTaxBefore = value?.ToString();
                original.UnknownTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.UnknownTaxBefore.ShouldBeEqualTo(original.UnknownTaxBefore??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_UnknownTaxAfter_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.UnknownTaxAfter = value?.ToString();
                original.UnknownTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.UnknownTaxAfter.ShouldBeEqualTo(original.UnknownTaxAfter??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_ActiveSuits_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.ActiveSuits = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.ActiveSuits.Key.ShouldBeEqualTo(original.ActiveSuits);
                fetchedModel.ActiveSuits.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_Judgments_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.Judgments = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.Judgments.Key.ShouldBeEqualTo(original.Judgments);
                fetchedModel.Judgments.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_HalfPayInclude_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.HalfPayInclude = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.HalfPayInclude.Key.ShouldBeEqualTo(original.HalfPayInclude);
                fetchedModel.HalfPayInclude.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_QuarterPayInclude_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.QuarterPayInclude = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.QuarterPayInclude.Key.ShouldBeEqualTo(original.QuarterPayInclude);
                fetchedModel.QuarterPayInclude.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_HalfPayType_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in AccountsOrTaxRecords.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.HalfPayType = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.HalfPayType.Key.ShouldBeEqualTo(original.HalfPayType);
                fetchedModel.HalfPayType.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_QuarterPayType_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in AccountsOrTaxRecords.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.QuarterPayType = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.QuarterPayType.Key.ShouldBeEqualTo(original.QuarterPayType);
                fetchedModel.QuarterPayType.Description.ShouldBeEqualTo(value.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_IncludeBankruptcyAccounts_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.IncludeBankruptcyAccounts = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.IncludeBankruptcyAccounts.ShouldBeEqualTo(original.IncludeBankruptcyAccounts);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_NonDelinquentTaxRecords_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.NonDelinquentTaxRecords = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.NonDelinquentTaxRecords.ShouldBeEqualTo(original.NonDelinquentTaxRecords);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_NotSubjectToAttorneyFees_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.NotSubjectToAttorneyFees = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.NotSubjectToAttorneyFees.ShouldBeEqualTo(original.NotSubjectToAttorneyFees);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_SpecificYearSelection_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.SpecificYearSelection = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.SpecificYearSelection.ShouldBeEqualTo(original.SpecificYearSelection);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_PriorYearRequirement_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in MustMustNotMay.GetAll().Concat(new MustMustNotMay[] { null }))
            {
                var original = Common.NewLetterTemplate();
                original.PriorYearRequirement = value?.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.PriorYearRequirement.Key.ShouldBeEqualTo(original.PriorYearRequirement ?? MustMustNotMay.GetDefault().Key);
                fetchedModel.PriorYearRequirement.Description.ShouldBeEqualTo((value ?? MustMustNotMay.GetDefault()).Description);
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_a_valid_CurrentYearRequirement_value__should_receive_that_value_on_the_Get_result_model()
        {
            foreach (var value in MustMustNotMay.GetAll().Concat(new MustMustNotMay[] { null }))
            {
                var original = Common.NewLetterTemplate();
                original.CurrentYearRequirement = value?.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

                fetchedModel.CurrentYearRequirement.Key.ShouldBeEqualTo(original.CurrentYearRequirement ?? MustMustNotMay.GetDefault().Key);
                fetchedModel.CurrentYearRequirement.Description.ShouldBeEqualTo((value ?? MustMustNotMay.GetDefault()).Description);
            }
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var original = Common.NewLetterTemplate();
            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

            fetchedModel.IsActive.ShouldBeTrue();

            SubcutaneousLetterTemplatesControllerWrapper.SetIsActive(fetchedModel.Id, false);
            fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

            fetchedModel.IsActive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DisplayOrderNumber()
        {
            var original = Common.NewLetterTemplate();
            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);

            fetchedModel.DisplayOrderNumber.ShouldBeGreaterThan(0);
        }
        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_valid_TaxCodeYear__should_receive_that_value_on_the_Create_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.TaxCodeYear = value?.ToString();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);
                fetchedModel.TaxCodeYear.ShouldBeEqualTo(original.TaxCodeYear??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_valid_TaxCodeDate__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.TaxCodeDate = new DateTime(2024, 12, 3).ToIso8601String();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);
            fetchedModel.TaxCodeDate.ShouldBeEqualTo(original.TaxCodeDate);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_valid_DeadlineDate_and_CalculateDeadlineDate_is_false__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.DeadlineDate = new DateTime(2024, 12, 3).ToIso8601String();
            original.CalculateDeadlineDate = false;

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);
            fetchedModel.DeadlineDate.ShouldBeEqualTo(original.DeadlineDate);
            fetchedModel.CalculateDeadlineDate.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_CalculateDeadlineDate_set_to_true__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.DeadlineDate = new DateTime(2024, 12, 3).ToIso8601String();
            original.CalculateDeadlineDate = true;

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);
            fetchedModel.DeadlineDate.ShouldBeEqualTo("");
            fetchedModel.CalculateDeadlineDate.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_IncludeSpanish_set_to_false__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.IncludeSpanish = false;

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);
            fetchedModel.IncludeSpanish.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created_with_IncludeSpanish_set_to_true__should_receive_that_value_on_the_Create_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.IncludeSpanish = true;

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var fetchedModel = SubcutaneousLetterTemplatesControllerWrapper.Get(savedModel.Id);
            fetchedModel.IncludeSpanish.ShouldBeTrue();
        }
    }
}
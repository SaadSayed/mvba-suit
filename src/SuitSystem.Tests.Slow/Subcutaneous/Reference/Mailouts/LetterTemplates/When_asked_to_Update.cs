using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Mailouts.LetterTemplates
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            var model = SubcutaneousLetterTemplatesControllerWrapper.Create(Common.NewLetterTemplate());
            model.Id = "x";
            SubcutaneousLetterTemplatesControllerWrapper.Update(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_letter_template_is_created__should_receive_ControlNumber_as_Id_on_the_Update_result_model()
        {
            var original = Common.NewLetterTemplate();
            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

            updatedModel.Id.ShouldNotContain("/"); // NOT ravendb id
            updatedModel.Id.ShouldNotContain(nameof(RavenLetterTemplate)); // NOT ravendb id
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_Name_value__should_receive_new_value_on_the_Update_result_model()
        {
            var original = Common.NewLetterTemplate();
            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.Name += " Bob";
            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

            updatedModel.Name.ShouldBeEqualTo(savedModel.Name);
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_Description_value__should_receive_new_value_on_the_Update_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.Description = Guid.NewGuid().ToString();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.Description += "X";
            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

            updatedModel.Description.ShouldBeEqualTo(savedModel.Description);
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_RenkimLetterCode_value__should_receive_new_value_on_the_Update_result_model()
        {
            var original = Common.NewLetterTemplate();
            original.RenkimLetterCode = Guid.NewGuid().ToString().Substring(0, 1);

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.RenkimLetterCode += "X";
            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

            updatedModel.RenkimLetterCode.ShouldBeEqualTo(savedModel.RenkimLetterCode);
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_MaxAccounts_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new[] { 1, 2, 3, 4, 5 })
            {
                var original = Common.NewLetterTemplate();
                original.MaxAccounts = value.ToString();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new[] { 1, 2, 3, 4, 5 })
                {
                    savedModel.MaxAccounts = value2.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.MaxAccounts.ShouldBeEqualTo(savedModel.MaxAccounts);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_TaxYearFilterType_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in TaxYearFilterType.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearFilterType = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in TaxYearFilterType.GetAll())
                {
                    savedModel.TaxYearFilterType = new KeyAndDescriptionReactModel(value2);
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.TaxYearFilterType.Key.ShouldBeEqualTo(savedModel.TaxYearFilterType.Key);
                    updatedModel.TaxYearFilterType.Description.ShouldBeEqualTo(savedModel.TaxYearFilterType.Description);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_PropertyTypes_value__should_receive_new_value_on_the_Update_result_model()
        {
            var options = PropertyAccountType.GetAll().ToArray();
            var random = new Random();
            for (var i = 1; i < options.Length + 1; i++)
            {
                var original = Common.NewLetterTemplate();
                original.PropertyTypes = Enumerable.Range(0, i)
                    .Select(x => options[random.Next(options.Length)].Key)
                    .Distinct()
                    .ToArray();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                for (var j = 1; j < options.Length + 1; j++)
                {
                    savedModel.PropertyTypes = Enumerable.Range(0, i)
                        .Select(x => options[random.Next(options.Length)])
                        .Distinct()
                        .Select(x=>new KeyAndDescriptionReactModel(x))
                        .ToArray();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);
                    updatedModel.PropertyTypes.ShouldNotBeNull();
                    updatedModel.PropertyTypes.Select(x=>x.Key).ToList().ShouldContainAll(savedModel.PropertyTypes.Select(x=>x.Key));
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_Holds_value__should_receive_new_value_on_the_Update_result_model()
        {
            var original = Common.NewLetterTemplate();
            Debug.Assert(!(original.Holds is null), "original.Holds != null");
            original.Holds.Count.ShouldBeEqualTo(1);

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var holdB = TestObjects.GetOrCreateHold("B");
            savedModel.Holds = new[] { holdB.Key };
            var copyOfUpdatedHolds = savedModel.Holds.ToList();

            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

            updatedModel.Holds.ShouldContainAll(copyOfUpdatedHolds);
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_TaxYearBegin_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearBegin = value?.ToString();
                original.TaxYearEnd = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.TaxYearBegin = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.TaxYearBegin.ShouldBeEqualTo(savedModel.TaxYearBegin??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_TaxYearEnd_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.TaxYearEnd = value?.ToString();
                original.TaxYearBegin = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.TaxYearEnd = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.TaxYearEnd.ShouldBeEqualTo(savedModel.TaxYearEnd??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_CantHaveTaxesBefore_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.CannotHaveTaxesBefore = value?.ToString();
                original.CannotHaveTaxesAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.CannotHaveTaxesBefore = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.CannotHaveTaxesBefore.ShouldBeEqualTo(savedModel.CannotHaveTaxesBefore??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_CantHaveTaxesAfter_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.CannotHaveTaxesAfter = value?.ToString();
                original.CannotHaveTaxesBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.CannotHaveTaxesAfter = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.CannotHaveTaxesAfter.ShouldBeEqualTo(savedModel.CannotHaveTaxesAfter??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_MostRecentTaxesAfter_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.MostRecentTaxesAfter = value?.ToString();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.MostRecentTaxesAfter = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.MostRecentTaxesAfter.ShouldBeEqualTo(savedModel.MostRecentTaxesAfter??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_RealTaxBefore_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.RealTaxBefore = value?.ToString();
                original.RealTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.RealTaxBefore = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.RealTaxBefore.ShouldBeEqualTo(savedModel.RealTaxBefore??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_RealTaxAfter_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.RealTaxAfter = value?.ToString();
                original.RealTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.RealTaxAfter = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.RealTaxAfter.ShouldBeEqualTo(savedModel.RealTaxAfter??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_PersonalTaxBefore_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.PersonalTaxBefore = value?.ToString();
                original.PersonalTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.PersonalTaxBefore = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.PersonalTaxBefore.ShouldBeEqualTo(savedModel.PersonalTaxBefore??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_PersonalTaxAfter_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.PersonalTaxAfter = value?.ToString();
                original.PersonalTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.PersonalTaxAfter = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.PersonalTaxAfter.ShouldBeEqualTo(savedModel.PersonalTaxAfter??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_OilTaxBefore_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OilTaxBefore = value?.ToString();
                original.OilTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.OilTaxBefore = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.OilTaxBefore.ShouldBeEqualTo(savedModel.OilTaxBefore??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_OilTaxAfter_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OilTaxAfter = value?.ToString();
                original.OilTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.OilTaxAfter = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.OilTaxAfter.ShouldBeEqualTo(savedModel.OilTaxAfter??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_MobileHomeTaxBefore_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.MobileHomeTaxBefore = value?.ToString();
                original.MobileHomeTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.MobileHomeTaxBefore = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.MobileHomeTaxBefore.ShouldBeEqualTo(savedModel.MobileHomeTaxBefore??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_MobileHomeTaxAfter_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.MobileHomeTaxAfter = value?.ToString();
                original.MobileHomeTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.MobileHomeTaxAfter = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.MobileHomeTaxAfter.ShouldBeEqualTo(savedModel.MobileHomeTaxAfter??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_OtherTaxBefore_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OtherTaxBefore = value?.ToString();
                original.OtherTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.OtherTaxBefore = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.OtherTaxBefore.ShouldBeEqualTo(savedModel.OtherTaxBefore??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_OtherTaxAfter_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.OtherTaxAfter = value?.ToString();
                original.OtherTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.OtherTaxAfter = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.OtherTaxAfter.ShouldBeEqualTo(savedModel.OtherTaxAfter??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_UnknownTaxBefore_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.UnknownTaxBefore = value?.ToString();
                original.UnknownTaxAfter = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.UnknownTaxBefore = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.UnknownTaxBefore.ShouldBeEqualTo(savedModel.UnknownTaxBefore??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_UnknownTaxAfter_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();
                original.UnknownTaxAfter = value?.ToString();
                original.UnknownTaxBefore = null;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new int?[] { null, 1959, 2004 })
                {
                    savedModel.UnknownTaxAfter = value2?.ToString();
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.UnknownTaxAfter.ShouldBeEqualTo(savedModel.UnknownTaxAfter??"");
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_ActiveSuits_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.ActiveSuits = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in IncludeExcludeOnly.GetAll())
                {
                    savedModel.ActiveSuits = new KeyAndDescriptionReactModel(value2);
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.ActiveSuits.Key.ShouldBeEqualTo(savedModel.ActiveSuits.Key);
                    updatedModel.ActiveSuits.Description.ShouldBeEqualTo(savedModel.ActiveSuits.Description);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_Judgments_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.Judgments = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in IncludeExcludeOnly.GetAll())
                {
                    savedModel.Judgments = new KeyAndDescriptionReactModel(value2);
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.Judgments.Key.ShouldBeEqualTo(savedModel.Judgments.Key);
                    updatedModel.Judgments.Description.ShouldBeEqualTo(savedModel.Judgments.Description);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_HalfPayInclude_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.HalfPayInclude = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in IncludeExcludeOnly.GetAll())
                {
                    savedModel.HalfPayInclude = new KeyAndDescriptionReactModel(value2);
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.HalfPayInclude.Key.ShouldBeEqualTo(savedModel.HalfPayInclude.Key);
                    updatedModel.HalfPayInclude.Description.ShouldBeEqualTo(savedModel.HalfPayInclude.Description);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_QuarterPayInclude_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in IncludeExcludeOnly.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.QuarterPayInclude = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in IncludeExcludeOnly.GetAll())
                {
                    savedModel.QuarterPayInclude = new KeyAndDescriptionReactModel(value2);
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.QuarterPayInclude.Key.ShouldBeEqualTo(savedModel.QuarterPayInclude.Key);
                    updatedModel.QuarterPayInclude.Description.ShouldBeEqualTo(savedModel.QuarterPayInclude.Description);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_HalfPayType_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in AccountsOrTaxRecords.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.HalfPayType = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in AccountsOrTaxRecords.GetAll())
                {
                    savedModel.HalfPayType = new KeyAndDescriptionReactModel(value2);
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.HalfPayType.Key.ShouldBeEqualTo(savedModel.HalfPayType.Key);
                    updatedModel.HalfPayType.Description.ShouldBeEqualTo(savedModel.HalfPayType.Description);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_QuarterPayType_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in AccountsOrTaxRecords.GetAll())
            {
                var original = Common.NewLetterTemplate();
                original.QuarterPayType = value.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in AccountsOrTaxRecords.GetAll())
                {
                    savedModel.QuarterPayType = new KeyAndDescriptionReactModel(value2);
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.QuarterPayType.Key.ShouldBeEqualTo(savedModel.QuarterPayType.Key);
                    updatedModel.QuarterPayType.Description.ShouldBeEqualTo(savedModel.QuarterPayType.Description);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_IncludeBankruptcyAccounts_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.IncludeBankruptcyAccounts = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new[] { true, false })
                {
                    savedModel.IncludeBankruptcyAccounts = value2;
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.IncludeBankruptcyAccounts.ShouldBeEqualTo(savedModel.IncludeBankruptcyAccounts);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_NonDelinquentTaxRecords_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.NonDelinquentTaxRecords = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new[] { true, false })
                {
                    savedModel.NonDelinquentTaxRecords = value2;
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.NonDelinquentTaxRecords.ShouldBeEqualTo(savedModel.NonDelinquentTaxRecords);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_NotSubjectToAttorneyFees_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.NotSubjectToAttorneyFees = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new[] { true, false })
                {
                    savedModel.NotSubjectToAttorneyFees = value2;
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.NotSubjectToAttorneyFees.ShouldBeEqualTo(savedModel.NotSubjectToAttorneyFees);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_SpecificYearSelection_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in new[] { true, false })
            {
                var original = Common.NewLetterTemplate();
                original.SpecificYearSelection = value;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in new[] { true, false })
                {
                    savedModel.SpecificYearSelection = value2;
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.SpecificYearSelection.ShouldBeEqualTo(savedModel.SpecificYearSelection);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_PriorYearRequirement_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in MustMustNotMay.GetAll().Concat(new MustMustNotMay[] { null }))
            {
                var original = Common.NewLetterTemplate();
                original.PriorYearRequirement = value?.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in MustMustNotMay.GetAll().Concat(new MustMustNotMay[] { null }))
                {
                    savedModel.PriorYearRequirement = new KeyAndDescriptionReactModel(value2);
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.PriorYearRequirement.Key.ShouldBeEqualTo((value2 ?? MustMustNotMay.GetDefault()).Key);
                    updatedModel.PriorYearRequirement.Description.ShouldBeEqualTo((value2 ?? MustMustNotMay.GetDefault()).Description);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_CurrentYearRequirement_value__should_receive_new_value_on_the_Update_result_model()
        {
            foreach (var value in MustMustNotMay.GetAll().Concat(new MustMustNotMay[] { null }))
            {
                var original = Common.NewLetterTemplate();
                original.CurrentYearRequirement = value?.Key;

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                foreach (var value2 in MustMustNotMay.GetAll().Concat(new MustMustNotMay[] { null }))
                {
                    savedModel.CurrentYearRequirement = new KeyAndDescriptionReactModel(value2);
                    var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

                    updatedModel.CurrentYearRequirement.Key.ShouldBeEqualTo((value2 ?? MustMustNotMay.GetDefault()).Key);
                    updatedModel.CurrentYearRequirement.Description.ShouldBeEqualTo((value2 ?? MustMustNotMay.GetDefault()).Description);
                }
            }
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var original = Common.NewLetterTemplate();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

            updatedModel.IsActive.ShouldBeTrue();
            SubcutaneousLetterTemplatesControllerWrapper.SetIsActive(savedModel.Id, false);
            updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);
            updatedModel.IsActive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DisplayOrderNumber()
        {
            var original = Common.NewLetterTemplate();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);

            updatedModel.DisplayOrderNumber.ShouldBeGreaterThan(0);
        }


        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_TaxCodeYear__should_receive_that_value_on_the_Update_result_model()
        {
            foreach (var value in new int?[] { null, SuitSystem.Core.Constants.Years.MinDateYear, 2024 })
            {
                var original = Common.NewLetterTemplate();

                var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
                savedModel.TaxCodeYear = value?.ToString();

                var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);
                updatedModel.TaxCodeYear.ShouldBeEqualTo(savedModel.TaxCodeYear??"");
            }
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_TaxCodeDate__should_receive_that_value_on_the_Update_result_model()
        {
            var original = Common.NewLetterTemplate();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.TaxCodeDate = new DateTime(2024, 12, 3).ToIso8601String();

            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);
            updatedModel.TaxCodeDate.ShouldBeEqualTo(savedModel.TaxCodeDate);
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_a_valid_DeadlineDate_and_CalculateDeadlineDate_is_false__should_receive_that_value_on_the_Update_result_model()
        {
            var original = Common.NewLetterTemplate();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.DeadlineDate = new DateTime(2024, 12, 3).ToIso8601String();
            savedModel.CalculateDeadlineDate = false;

            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);
            updatedModel.DeadlineDate.ShouldBeEqualTo(savedModel.DeadlineDate);
            updatedModel.CalculateDeadlineDate.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_CalculateDeadlineDate_set_to_true__should_receive_that_value_on_the_Update_result_model()
        {
            var original = Common.NewLetterTemplate();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.DeadlineDate = new DateTime(2024, 12, 3).ToIso8601String();
            savedModel.CalculateDeadlineDate = true;

            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);
            updatedModel.DeadlineDate.ShouldBeEqualTo("");
            updatedModel.CalculateDeadlineDate.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_IncludeSpanish_set_to_false__should_receive_that_value_on_the_Update_result_model()
        {
            var original = Common.NewLetterTemplate();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.IncludeSpanish = false;

            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);
            updatedModel.IncludeSpanish.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_letter_template_has_IncludeSpanish_set_to_true__should_receive_that_value_on_the_Update_result_model()
        {
            var original = Common.NewLetterTemplate();

            var savedModel = SubcutaneousLetterTemplatesControllerWrapper.Create(original);
            savedModel.IncludeSpanish = true;

            var updatedModel = SubcutaneousLetterTemplatesControllerWrapper.Update(savedModel);
            updatedModel.IncludeSpanish.ShouldBeTrue();
        }
    }
}
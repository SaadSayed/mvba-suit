using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_React
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsReactController>(c => c.Create(null));
        }

        [Test]
        [Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new LegalDocumentReactModel();

            SubcutaneousLegalDocumentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.Name = null;

            SubcutaneousLegalDocumentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            model.Name = new string('x', LegalDocumentMap.NameMaxLength + 1);

            SubcutaneousLegalDocumentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_BaseFileName__should_return_an_error_alert()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.BaseFileName = null;

            SubcutaneousLegalDocumentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_BaseFileName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            model.BaseFileName = new string('x', LegalDocumentMap.BaseFileNameMaxLength + 1);

            SubcutaneousLegalDocumentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_DocumentType_is_null__should_return_an_error_alert()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.DocumentType = null;

            SubcutaneousLegalDocumentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_DocumentType_is_empty__should_return_an_error_alert()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            model.DocumentType = new KeyAndDescriptionReactModel("", "");

            SubcutaneousLegalDocumentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_DocumentType_is_invalid__should_return_an_error_alert()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            model.DocumentType = new KeyAndDescriptionReactModel(Guid.NewGuid().ToString(), "");

            SubcutaneousLegalDocumentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            SubcutaneousLegalDocumentsReactControllerWrapper.Create(model); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_the_Inactive()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.Inactive.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_the_Id()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BaseFileName()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.BaseFileName.ShouldBeEqualTo(model.BaseFileName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DocumentType()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            var expected = new KeyAndDescriptionReactModel(DocumentType.GetFor(model.DocumentType.Key));
            createResult.DocumentType.Key.ShouldBeEqualTo(expected.Key);
            createResult.DocumentType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given__should_populate_IsSubsequentFiling()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSubsequentFiling = true;
            model.IsInitialFiling = false;

            var createResult =SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSubsequentFiling.ShouldBeTrue();
            createResult.IsInitialFiling.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsInitialFiling()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSubsequentFiling = false;
            model.IsInitialFiling = true;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSubsequentFiling.ShouldBeFalse();
            createResult.IsInitialFiling.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_IsInitialFiling_and_IsSubsequentFiling__should_populate_the_model()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSubsequentFiling = true;
            model.IsInitialFiling = true;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSubsequentFiling.ShouldBeTrue();
            createResult.IsInitialFiling.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_neither_IsInitialFiling_nor_IsSubsequentFiling__should_populate_the_model()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSubsequentFiling = false;
            model.IsInitialFiling = false;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSubsequentFiling.ShouldBeFalse();
            createResult.IsInitialFiling.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsSuitCaseType()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSuitCaseType = true;
            model.IsBankruptcyCaseType = false;
            model.IsTaxWarrantCaseType = false;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSuitCaseType.ShouldBeTrue();
            createResult.IsBankruptcyCaseType.ShouldBeFalse();
            createResult.IsTaxWarrantCaseType.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsBankruptcyCaseType()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSuitCaseType = false;
            model.IsBankruptcyCaseType = true;
            model.IsTaxWarrantCaseType = false;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSuitCaseType.ShouldBeFalse();
            createResult.IsBankruptcyCaseType.ShouldBeTrue();
            createResult.IsTaxWarrantCaseType.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsTaxWarrantCaseType()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSuitCaseType = false;
            model.IsBankruptcyCaseType = false;
            model.IsTaxWarrantCaseType = true;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSuitCaseType.ShouldBeFalse();
            createResult.IsBankruptcyCaseType.ShouldBeFalse();
            createResult.IsTaxWarrantCaseType.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_IsSuitCaseType_and_IsBankruptcyCaseType__should_populate_the_model()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSuitCaseType = true;
            model.IsBankruptcyCaseType = true;
            model.IsTaxWarrantCaseType = false;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSuitCaseType.ShouldBeTrue();
            createResult.IsBankruptcyCaseType.ShouldBeTrue();
            createResult.IsTaxWarrantCaseType.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_IsSuitCaseType_and_IsTaxWarrantCaseType__should_populate_the_model()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSuitCaseType = true;
            model.IsBankruptcyCaseType = false;
            model.IsTaxWarrantCaseType = true;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSuitCaseType.ShouldBeTrue();
            createResult.IsBankruptcyCaseType.ShouldBeFalse();
            createResult.IsTaxWarrantCaseType.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_IsBankruptcyCaseType_and_IsTaxWarrantCaseType__should_populate_the_model()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSuitCaseType = false;
            model.IsBankruptcyCaseType = true;
            model.IsTaxWarrantCaseType = true;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSuitCaseType.ShouldBeFalse();
            createResult.IsBankruptcyCaseType.ShouldBeTrue();
            createResult.IsTaxWarrantCaseType.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_IsSuitCaseType_and_IsBankruptcyCaseType_and_IsTaxWarrantCaseType__should_populate_the_model()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSuitCaseType = true;
            model.IsBankruptcyCaseType = true;
            model.IsTaxWarrantCaseType = true;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSuitCaseType.ShouldBeTrue();
            createResult.IsBankruptcyCaseType.ShouldBeTrue();
            createResult.IsTaxWarrantCaseType.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_neither_IsSuitCaseType_nor_IsBankruptcyCaseType_nor_IsTaxWarrantCaseType__should_populate_the_model()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSuitCaseType = false;
            model.IsBankruptcyCaseType = false;
            model.IsTaxWarrantCaseType = false;

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            createResult.IsSuitCaseType.ShouldBeFalse();
            createResult.IsBankruptcyCaseType.ShouldBeFalse();
            createResult.IsTaxWarrantCaseType.ShouldBeFalse();
        }
    }
}
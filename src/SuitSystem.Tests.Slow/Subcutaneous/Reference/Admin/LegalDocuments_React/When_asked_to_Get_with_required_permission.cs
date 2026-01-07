using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_React
{
    [TestFixture]
    public class When_asked_to_Get_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsReactController>(c => c.Create(null));
        }

        [Test]
        [Retry(2)]
        public void Given_null_id__should_return_an_error_alert()
        {
            SubcutaneousLegalDocumentsReactControllerWrapper.Get(null, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_empty_id__should_return_an_error_alert()
        {
            SubcutaneousLegalDocumentsReactControllerWrapper.Get("", expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_invalid_id__should_return_an_error_alert()
        {
            SubcutaneousLegalDocumentsReactControllerWrapper.Get(Guid.NewGuid().ToString(), expectSuccess: false, expectedStatusCode:404);
        }

        [Test]
        [Retry(2)]
        public void Given_item_exists__should_return_a_success_alert()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Inactive()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(createResult.Id);
            getResult.Inactive.ShouldBeFalse();

            SubcutaneousLegalDocumentsReactControllerWrapper.Delete(createResult.Id);
            getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(createResult.Id);
            getResult.Inactive.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldBeEqualTo(createResult.Id);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_BaseFileName()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.BaseFileName.ShouldBeEqualTo(model.BaseFileName);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_DocumentType()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            var expected = new KeyAndDescriptionReactModel(DocumentType.GetFor(model.DocumentType.Key));
            getResult.DocumentType.Key.ShouldBeEqualTo(expected.Key);
            getResult.DocumentType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsSubsequentFiling()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSubsequentFiling = true;
            model.IsInitialFiling = false;

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSubsequentFiling.ShouldBeTrue();
            getResult.IsInitialFiling.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsInitialFiling()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSubsequentFiling = false;
            model.IsInitialFiling = true;

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSubsequentFiling.ShouldBeFalse();
            getResult.IsInitialFiling.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_IsInitialFiling_and_IsSubsequentFiling__should_populate_the_model()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSubsequentFiling = true;
            model.IsInitialFiling = true;

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSubsequentFiling.ShouldBeTrue();
            getResult.IsInitialFiling.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_neither_IsInitialFiling_nor_IsSubsequentFiling__should_populate_the_model()
        {
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);
            model.IsSubsequentFiling = false;
            model.IsInitialFiling = false;

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSubsequentFiling.ShouldBeFalse();
            getResult.IsInitialFiling.ShouldBeFalse();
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

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSuitCaseType.ShouldBeTrue();
            getResult.IsBankruptcyCaseType.ShouldBeFalse();
            getResult.IsTaxWarrantCaseType.ShouldBeFalse();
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

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSuitCaseType.ShouldBeFalse();
            getResult.IsBankruptcyCaseType.ShouldBeTrue();
            getResult.IsTaxWarrantCaseType.ShouldBeFalse();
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

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSuitCaseType.ShouldBeFalse();
            getResult.IsBankruptcyCaseType.ShouldBeFalse();
            getResult.IsTaxWarrantCaseType.ShouldBeTrue();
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

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSuitCaseType.ShouldBeTrue();
            getResult.IsBankruptcyCaseType.ShouldBeTrue();
            getResult.IsTaxWarrantCaseType.ShouldBeFalse();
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

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSuitCaseType.ShouldBeTrue();
            getResult.IsBankruptcyCaseType.ShouldBeFalse();
            getResult.IsTaxWarrantCaseType.ShouldBeTrue();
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

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSuitCaseType.ShouldBeFalse();
            getResult.IsBankruptcyCaseType.ShouldBeTrue();
            getResult.IsTaxWarrantCaseType.ShouldBeTrue();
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

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSuitCaseType.ShouldBeTrue();
            getResult.IsBankruptcyCaseType.ShouldBeTrue();
            getResult.IsTaxWarrantCaseType.ShouldBeTrue();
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

            var getResult = SubcutaneousLegalDocumentsReactControllerWrapper.Get(SubcutaneousLegalDocumentsReactControllerWrapper.Create(model).Id);
            getResult.IsSuitCaseType.ShouldBeFalse();
            getResult.IsBankruptcyCaseType.ShouldBeFalse();
            getResult.IsTaxWarrantCaseType.ShouldBeFalse();
        }
    }
}
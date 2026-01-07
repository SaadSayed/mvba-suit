using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private LegalDocumentReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsReactController>(c => c.Create(null));
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.Name = null;

            SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BaseFileName__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.BaseFileName = null;

            SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_DocumentType__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.DocumentType = null;

            SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            _saved.Name += "x";

            var updated = SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved);
            updated.Name.ShouldBeEqualTo(_saved.Name);
        }

        [Test][Retry(2)]
        public void Given_DocumentType_is_changed__should_return_a_success_alert()
        {
            var documentType = DocumentType.AdLitemAnswer;
            _saved.DocumentType = new KeyAndDescriptionReactModel(documentType);

            var updated = SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved);
            var expected = new KeyAndDescriptionReactModel(documentType);
            updated.DocumentType.Key.ShouldBeEqualTo(expected.Key);
            updated.DocumentType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_BaseFileName_is_changed__should_return_a_success_alert_AND__inactivate_the_original_AND_create_and_return_the_id_of_a_new_one()
        {
            var originalBaseFileName = _saved.BaseFileName;
            _saved.BaseFileName = "x";

            var updated = SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved);
            updated.BaseFileName.ShouldBeEqualTo(_saved.BaseFileName);
            updated.Id.ShouldNotBeEqualTo(_saved.Id);

            var legalDocuments = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<LegalDocument>().Where(x => x.BaseFileName == originalBaseFileName).ToList();
            legalDocuments.Count.ShouldBeEqualTo(1);
            var original = legalDocuments.Single();
            original.Id.ToString().ShouldBeEqualTo(_saved.Id);
            original.Inactive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_IsSuitCaseType_is_changed__should_populate_the_model()
        {
            _saved.IsSuitCaseType = true;

            var updated = SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved);
            updated.IsSuitCaseType.ShouldBeEqualTo(_saved.IsSuitCaseType);
        }

        [Test][Retry(2)]
        public void Given_IsTaxWarrantCaseType_is_changed__should_populate_the_model()
        {
            _saved.IsTaxWarrantCaseType = true;

            var updated = SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved);
            updated.IsTaxWarrantCaseType.ShouldBeEqualTo(_saved.IsTaxWarrantCaseType);
        }

        [Test][Retry(2)]
        public void Given_IsBankruptcyCaseType_is_changed__should_populate_the_model()
        {
            _saved.IsBankruptcyCaseType = true;

            var updated = SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved);
            updated.IsBankruptcyCaseType.ShouldBeEqualTo(_saved.IsBankruptcyCaseType);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.Name = new string('x', LegalDocumentMap.NameMaxLength + 1);

            SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_BaseFileName_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.BaseFileName = new string('x', LegalDocumentMap.BaseFileNameMaxLength + 1);

            SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_IsInitialFiling_is_changed__should_populate_the_model()
        {
            _saved.IsInitialFiling = !_saved.IsInitialFiling;

            var updated = SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved);
            updated.IsInitialFiling.ShouldBeEqualTo(_saved.IsInitialFiling);
        }

        [Test]
        [Retry(2)]
        public void Given_IsSubsequentFiling_is_changed__should_populate_the_model()
        {
            _saved.IsSubsequentFiling = !_saved.IsSubsequentFiling;

            var updated = SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved);
            updated.IsSubsequentFiling.ShouldBeEqualTo(_saved.IsSubsequentFiling);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Inactive()
        {
            _saved.IsSubsequentFiling = !_saved.IsSubsequentFiling;

            var updated = SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved);
            updated.Inactive.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_LegalDocument_is_inactive__should_return_an_error_alert()
        {
            SubcutaneousLegalDocumentsReactControllerWrapper.Delete(_saved.Id);

            _saved.IsSubsequentFiling = !_saved.IsSubsequentFiling;

            SubcutaneousLegalDocumentsReactControllerWrapper.Update(_saved, expectSuccess:false, expectedMessage: UpdateLegalDocumentReact.InactiveLegalDocumentsCannotBeChanged);
        }
    }
}
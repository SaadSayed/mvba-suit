using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = SubcutaneousLegalDocumentsControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLegalDocumentsControllerWrapper.Save(model);

            var saved = SubcutaneousLegalDocumentsControllerWrapper.Edit(saveResult.Id);
            saved.Name.ShouldNotBeNull();
            saved.Name.ShouldBeEqualTo(model.Name);
            saved.DocumentType.SelectedValue?.Key.ShouldBeEqualTo(model.DocumentType.SelectedValue?.Key);
            saved.BaseFileName.ShouldBeEqualTo(model.BaseFileName);
        }


        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_FilingTypes__should_populate_the_model()
        {
            var model = SubcutaneousLegalDocumentsControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.FilingTypes = new[] { GetEFileTexasFilingTypesDropDownList.GetItem(EFileTexasFilingType.Both).ToKeyValue() };
            model.FilingTypes.Single().Selected = true;

            var saved = SubcutaneousLegalDocumentsControllerWrapper.Save(model);
            saved.FilingTypes.ShouldNotBeNull();
            var selected = saved.FilingTypes.Where(x => x.Selected).ToList();
            selected.Single().Key.ShouldBeEqualTo(model.FilingTypes.Single().Key);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsSuitCaseType__should_populate_the_model()
        {
            var model = SubcutaneousLegalDocumentsControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.IsSuitCaseType = true;

            var saved = SubcutaneousLegalDocumentsControllerWrapper.Save(model);
            saved.IsSuitCaseType.ShouldBeEqualTo(model.IsSuitCaseType);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsTaxWarrantCaseType__should_populate_the_model()
        {
            var model = SubcutaneousLegalDocumentsControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.IsTaxWarrantCaseType = true;

            var saved = SubcutaneousLegalDocumentsControllerWrapper.Save(model);
            saved.IsTaxWarrantCaseType.ShouldBeEqualTo(model.IsTaxWarrantCaseType);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsBankruptcyCaseType__should_populate_the_model()
        {
            var model = SubcutaneousLegalDocumentsControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.IsBankruptcyCaseType = true;

            var saved = SubcutaneousLegalDocumentsControllerWrapper.Save(model);
            saved.IsBankruptcyCaseType.ShouldBeEqualTo(model.IsBankruptcyCaseType);
        }
    }
}
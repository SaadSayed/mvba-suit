using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_React
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsReactController>(c => c.Create(null));
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsReactController>(c => c.Delete(null));
        }

        [Test]
        [Retry(2)]
        public void Given_null_id__should_return_an_error_alert()
        {
            SubcutaneousLegalDocumentsReactControllerWrapper.Delete(null, expectSuccess: false, expectedStatusCode:422);
        }

        [Test]
        [Retry(2)]
        public void Given_empty_id__should_return_an_error_alert()
        {
            SubcutaneousLegalDocumentsReactControllerWrapper.Delete("", expectSuccess: false, expectedStatusCode:422);
        }

        [Test]
        [Retry(2)]
        public void Given_invalid_id__should_return_an_error_alert()
        {
            SubcutaneousLegalDocumentsReactControllerWrapper.Delete(Guid.NewGuid().ToString(), expectSuccess: false, expectedStatusCode:404);
        }

        [Test][Retry(2)]
        public void Given_id_for_existing_active_legal_document__should_marked_it_inactive()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsReactController>(c => c.Create(null));
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);

            var result = SubcutaneousLegalDocumentsReactControllerWrapper.Delete(saveResult.Id);
            result.IsSuccess().ShouldBeTrue(() => result.Text);

            var legalDocument = IoCUtility.GetInstance<IMediator>().GetLegalDocument(saveResult.Id);
            legalDocument.Inactive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_id_for_existing_inactive_legal_document__should_return_success()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsReactController>(c => c.Create(null));
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);

            var result = SubcutaneousLegalDocumentsReactControllerWrapper.Delete(saveResult.Id);
            result.IsSuccess().ShouldBeTrue(() => result.Text);


            SubcutaneousLegalDocumentsReactControllerWrapper.Delete(saveResult.Id, expectSuccess:true);
        }
    }
}
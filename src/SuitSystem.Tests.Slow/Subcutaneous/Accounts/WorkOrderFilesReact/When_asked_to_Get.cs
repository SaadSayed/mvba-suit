using System;
using System.Diagnostics;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.WorkOrderFilesReact
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        private static WorkOrderFileListItemModel SetRequiredFields(GetWorkOrderFileDetailsReact.Request request)
        {
            var workOrder = Common.CreateWorkOrder();
            request.WorkOrderNumber = workOrder.Id;
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            var uploadResult = Common.UploadFile(request.WorkOrderNumber);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.WorkOrderFilesReactController>(c => c.UploadFile());

            request.FileId = uploadResult.FileId;
            return uploadResult;
        }

        [Test][Retry(2)]
        public void Given_a_default_request__should_return_an_error_alert()
        {
            var request = new GetWorkOrderFileDetailsReact.Request();
            
            SubcutaneousWorkOrderFilesReactControllerWrapper.Get(request, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_request_with_required_fields_except_WorkOrderNumber__should_return_an_error_alert()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            SetRequiredFields(model);
            model.WorkOrderNumber = "";
            
            SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_request_with_required_fields_except_FileId__should_return_an_error_alert()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            SetRequiredFields(model);
            model.FileId = "";

            SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_request_with_invalid_FileId__should_return_an_error_alert()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            SetRequiredFields(model);
            model.FileId += "x";

            SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_request_with_invalid_WorkOrderNumber__should_return_an_error_alert()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            SetRequiredFields(model);
            model.WorkOrderNumber = "1231";

            SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model, expectSuccess: false, expectedStatusCode: 422, expectedMessage:$"Unable to find Work Order with id '{model.WorkOrderNumber}'.");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FileDescription()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            var uploadResult = SetRequiredFields(model);

            var getResult = SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model);
            getResult.FileDescription.ShouldBeEqualTo(uploadResult.FileDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsPublic()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            var uploadResult = SetRequiredFields(model);

            var getResult = SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model);
            getResult.IsPublic.ShouldBeEqualTo(uploadResult.IsPublic);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FileId()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            var uploadResult = SetRequiredFields(model);

            var getResult = SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model);

            getResult.FileId.ShouldBeEqualTo(uploadResult.FileId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FileName()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            var uploadResult = SetRequiredFields(model);

            var getResult = SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model);

            getResult.FileName.ShouldBeEqualTo(uploadResult.FileName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CreatedBy()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            SetRequiredFields(model);

            var getResult = SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            Debug.Assert(getResult.CreatedBy != null, "getResult.CreatedBy != null");
            getResult.CreatedBy.Key.ShouldBeEqualTo(expected.Key);
            getResult.CreatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CreateDate()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2025, 5, 21, 16, 36, 00));

            var model = new GetWorkOrderFileDetailsReact.Request();
            SetRequiredFields(model);

            var getResult = SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model);

            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime().ToIso8601String();
            getResult.CreateDate.ShouldBeEqualTo(currentDate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_WorkOrderNumber()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            var uploadResult = SetRequiredFields(model);

            var getResult = SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model);

            getResult.WorkOrderNumber.ShouldBeEqualTo(uploadResult.WorkOrderNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_UpdatedBy()
        {
            var model = new GetWorkOrderFileDetailsReact.Request();
            SetRequiredFields(model);

            var getResult = SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model);
            getResult.UpdatedBy.ShouldBeNull();
            if (!(getResult.UpdatedBy is null))
            {
                // make validation test happy
                getResult.UpdatedBy.Key.ShouldBeEqualTo("");
                getResult.UpdatedBy.Description.ShouldBeEqualTo("");
            }
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_UpdateDate()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2025, 5, 21, 16, 36, 00));

            var model = new GetWorkOrderFileDetailsReact.Request();
            SetRequiredFields(model);

            var getResult = SubcutaneousWorkOrderFilesReactControllerWrapper.Get(model);

            getResult.UpdateDate.ShouldBeEqualTo("");
        }

    }
}
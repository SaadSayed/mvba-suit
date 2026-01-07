using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendantFiles_React
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonDefendantFilesReactController>(x => x.Upload());
        }

        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<CommonDefendant>());
        }


        [Test][Retry(2)]
        public void Given_a_default_request__should_return_an_error_alert()
        {
            var request = new ReferenceFileReactModel();
            
            SubcutaneousCommonDefendantFilesReactControllerWrapper.Update(request, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_request_with_required_fields_except_FileDescription__should_return_an_error_alert()
        {
            var model = new ReferenceFileReactModel();
            Common.SetRequiredFields(model);
            model.Description = "";

            SubcutaneousCommonDefendantFilesReactControllerWrapper.Update(model, expectSuccess: false);
        }


        [Test][Retry(2)]
        public void Given_request_with_required_fields_except_Id__should_return_an_error_alert()
        {
            var model = new ReferenceFileReactModel();
            Common.SetRequiredFields(model);
            model.Id = "";

            SubcutaneousCommonDefendantFilesReactControllerWrapper.Update(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_request_with_invalid_Id__should_return_an_error_alert()
        {
            var model = new ReferenceFileReactModel();
            Common.SetRequiredFields(model);
            model.Id += "0";

            SubcutaneousCommonDefendantFilesReactControllerWrapper.Update(model, expectSuccess: false, expectedStatusCode:404, expectedMessage: $"Unable to find Common Defendant File with id '{model.Id}'.");
        }

        [Test][Retry(2)]
        public void Given_success_and_changed_FileDescription__should_populate_FileDescription()
        {
            var model = new ReferenceFileReactModel();
            Common.SetRequiredFields(model);
            model.Description = "qqq";

            var result = SubcutaneousCommonDefendantFilesReactControllerWrapper.Update(model);
            result.Description.ShouldBeEqualTo(model.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new ReferenceFileReactModel();
            Common.SetRequiredFields(model);

            var result = SubcutaneousCommonDefendantFilesReactControllerWrapper.Update(model);

            result.Id.ShouldBeEqualTo(model.Id);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FileName()
        {
            var commonDefendantId = Common.CreateCommonDefendant();
            var model = new ReferenceFileReactModel();
            Common.SetRequiredFields(model, commonDefendantId);

            var listResult = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantId);
            listResult.Count.ShouldBeEqualTo(1);
            var item = listResult.First();

            var result = SubcutaneousCommonDefendantFilesReactControllerWrapper.Update(model);

            result.FileName.ShouldBeEqualTo(item.FileName);
        }

        [Test][Retry(2)]
        public void Given_Description_is_changed__should_populate_LastUpdatedBy()
        {
            var model = new ReferenceFileReactModel();
            Common.SetRequiredFields(model);

            model.Description = Guid.NewGuid().ToString();

            var result = SubcutaneousCommonDefendantFilesReactControllerWrapper.Update(model);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            result.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            result.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedAt()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2025, 5, 21, 16, 36, 00));

            var model = new ReferenceFileReactModel();
            Common.SetRequiredFields(model);

            var result = SubcutaneousCommonDefendantFilesReactControllerWrapper.Update(model);

            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime().ToIso8601String();
            result.LastUpdatedAt.ShouldBeEqualTo(currentDate);
        }
    }
}
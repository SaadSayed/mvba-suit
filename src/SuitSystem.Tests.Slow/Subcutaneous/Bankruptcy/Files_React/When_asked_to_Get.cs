using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Files_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }


        [Test][Retry(2)]
        public void Given_a_default_request__should_return_an_error_alert()
        {
            var request = new GetBankruptcyFileDetailsReact.Request();
            
            SubcutaneousBankruptcyFilesReactControllerWrapper.Get(request, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_request_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new GetBankruptcyFileDetailsReact.Request();
            Common.SetRequiredFields(model);
            model.BankruptcyCaseId = "";
            
            SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_request_with_required_fields_except_Key__should_return_an_error_alert()
        {
            var model = new GetBankruptcyFileDetailsReact.Request();
            Common.SetRequiredFields(model);
            model.Key = "";

            SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_request_with_invalid_Key__should_return_an_error_alert()
        {
            var model = new GetBankruptcyFileDetailsReact.Request();
            Common.SetRequiredFields(model);
            model.Key += "x";

            SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_request_with_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new GetBankruptcyFileDetailsReact.Request();
            Common.SetRequiredFields(model);
            model.BankruptcyCaseId = "1231";

            SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FileDescription()
        {
            var model = new GetBankruptcyFileDetailsReact.Request();
            var file = Common.SetRequiredFields(model);

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model);
            result.FileDescription.ShouldBeEqualTo(file.FileDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FileType()
        {
            var model = new GetBankruptcyFileDetailsReact.Request();
            var file = Common.SetRequiredFields(model);

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model);
            result.FileType.Key.ShouldBeEqualTo(file.FileType.Key);
            result.FileType.Description.ShouldBeEqualTo(file.FileType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsStamped()
        {
            var model = new GetBankruptcyFileDetailsReact.Request();
            var file = Common.SetRequiredFields(model);

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model);
            result.IsStamped.ShouldBeEqualTo(file.IsStamped);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new GetBankruptcyFileDetailsReact.Request();
            Common.SetRequiredFields(model);

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model);

            result.Key.ShouldBeEqualTo(model.Key);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FileName()
        {
            var model = new GetBankruptcyFileDetailsReact.Request();
            var file = Common.SetRequiredFields(model);

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model);

            result.FileName.ShouldBeEqualTo(file.FileName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedBy()
        {
            var model = new GetBankruptcyFileDetailsReact.Request();
            Common.SetRequiredFields(model);

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            result.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            result.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedAt()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2025, 5, 21, 16, 36, 00));

            var model = new GetBankruptcyFileDetailsReact.Request();
            Common.SetRequiredFields(model);

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Get(model);

            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime().ToIso8601String();
            result.LastUpdatedAt.ShouldBeEqualTo(currentDate);
        }
    }
}
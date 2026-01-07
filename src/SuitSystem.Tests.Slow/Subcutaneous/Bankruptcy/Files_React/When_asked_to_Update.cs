using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Files_React
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }


        [Test][Retry(2)]
        public void Given_a_default_request__should_return_an_error_alert()
        {
            var request = new UpdateBankruptcyFileReact.Request();
            
            SubcutaneousBankruptcyFilesReactControllerWrapper.Update(request, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_request_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);
            model.BankruptcyCaseId = "";
            
            SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_request_with_required_fields_except_FileDescription__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);
            model.FileDescription = "";

            SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_request_with_required_fields_except_FileTypeId__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);
            model.FileTypeId = "";

            SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_request_with_required_fields_except_Key__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);
            model.Key = "";

            SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_request_with_invalid_Key__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);
            model.Key += "x";

            SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_request_with_invalid_FileTypeId__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);
            model.FileTypeId = "1231";

            SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_request_with_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);
            model.BankruptcyCaseId = "1231";

            SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_success_and_changed_FileDescription__should_populate_FileDescription()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);
            model.FileDescription = "qqq";

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model);
            result.FileDescription.ShouldBeEqualTo(model.FileDescription);
        }

        [Test][Retry(2)]
        public void Given_success_and_changed_FileTypeId__should_populate_FileType()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);

            var fileTypes = SubcutaneousListsControllerWrapper.GetBankruptcyFileTypes().Where(x=>x.Key != model.FileTypeId).ToList();
            var fileType = fileTypes[new Random().Next(fileTypes.Count)];
            
            model.FileTypeId = fileType.Key;

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model);
            result.FileType.Key.ShouldBeEqualTo(fileType.Key);
            result.FileType.Description.ShouldBeEqualTo(fileType.Description);
        }

        [Test][Retry(2)]
        public void Given_success_and_changed_IsStamped__should_populate_IsStamped()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);

            model.IsStamped = !model.IsStamped;

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model);
            result.IsStamped.ShouldBeEqualTo(model.IsStamped);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);

            model.IsStamped = !model.IsStamped;

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model);

            result.Key.ShouldNotBeNull();
            result.Key.ShouldNotBeEmpty();
            var fileNameParts = ConvertToFileReactModel.ConvertUrlSafeFileKeyToFileNameParts(result.Key);
            fileNameParts.Item1.ShouldBeEqualTo(model.BankruptcyCaseId);
            fileNameParts.Item2.ShouldNotBeEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FileName()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);

            var listResult = SubcutaneousBankruptcyFilesReactControllerWrapper.List(model.BankruptcyCaseId);
            listResult.Count.ShouldBeEqualTo(1);
            var item = listResult.First();

            model.IsStamped = !model.IsStamped;

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model);

            result.FileName.ShouldBeEqualTo(item.FileName);
        }

        [Test][Retry(2)]
        public void Given_file_description_is_changed__should_populate_LastUpdatedBy()
        {
            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);

            model.FileDescription = Guid.NewGuid().ToString();
            model.IsStamped = !model.IsStamped;

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var expected = new KeyAndDescriptionReactModel(mediator.CurrentUser());
            result.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            result.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedAt()
        {
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2025, 5, 21, 16, 36, 00));

            var model = new UpdateBankruptcyFileReact.Request();
            Common.SetRequiredFields(model);

            model.IsStamped = !model.IsStamped;

            var result = SubcutaneousBankruptcyFilesReactControllerWrapper.Update(model);

            var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDateTime().ToIso8601String();
            result.LastUpdatedAt.ShouldBeEqualTo(currentDate);
        }
    }
}
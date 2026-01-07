using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCoPlaintiffsControllerWrapper
    {
        public static Alert Delete(IList<string> itemIds, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteMultipleCommonCoPlaintiffsById.Request
            {
                ItemIds = itemIds
            };
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffsController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static CommonCoPlaintiffModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffsController, ReactResponseModel<CommonCoPlaintiffModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<CommonCoPlaintiffListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffsController, ReactResponseListModel<CommonCoPlaintiffListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static CommonCoPlaintiffModel Create(CommonCoPlaintiffModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateCommonCoPlaintiff.Request>();
            // ReSharper disable once AssignNullToNotNullAttribute
            request.CoPlaintiffTypeId = model.CoPlaintiffType.Identifier;
            request.ScheduleDisplayType = model.ScheduleDisplay.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffsController, ReactResponseModel<CommonCoPlaintiffModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static CommonCoPlaintiffModel Update(CommonCoPlaintiffModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateCommonCoPlaintiff.Request>();
            // ReSharper disable once AssignNullToNotNullAttribute
            request.CoPlaintiffTypeId = model.CoPlaintiffType.Identifier;
            request.ScheduleDisplayType = model.ScheduleDisplay.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffsController, ReactResponseModel<CommonCoPlaintiffModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        [CanBeNull]
        public static string PrintLabels(IList<string> selectedIds)
        {
            var request = new GenerateMultipleCommonCoPlaintiffAddressLabelsInOneFile.Request
            {
                ItemIds = selectedIds
            };
            var coPlaintiffsController = IoCUtility.GetInstance<CoPlaintiffsController>();
            var result = coPlaintiffsController.PrintLabels(request);
            if (!(result is QueuedDeleteFileResult fileResult))
            {
                Assert.Fail("Expected " + nameof(QueuedDeleteFileResult));
                return null; // unreachable
            }

            fileResult.FileName.ShouldNotBeNull();
            return fileResult.FileName;
        }
    }
}

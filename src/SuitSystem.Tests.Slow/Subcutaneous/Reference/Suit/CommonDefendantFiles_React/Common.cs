using System;
using System.IO;
using System.Linq;
using System.Reflection;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendantFiles_React
{
    public static class Common
    {
        private const string TestFileName = "test";

        private static string SetupTestFile()
        {
            var partialPath = $".\\{TestFileName}.pdf";
            // ReSharper disable once AssignNullToNotNullAttribute
            var testFile = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);

            var path = new FileInfo(testFile).FullName;

            var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
            if (fileSystemService.FileExists(path))
            {
                return path;
            }
            fileSystemService.Writefile(path, "this is a test");
            return path;
        }

        public static ReferenceFileReactModel UploadFile(string commonDefendantId)
        {
            var testFilePath = SetupTestFile();

            SubcutaneousCommonDefendantFilesReactControllerWrapper.Upload(testFilePath, "it has spaces", true, commonDefendantId);

            return SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantId).Single();
        }
       

        public static void SetRequiredFields(UpdateCommonDefendantFileReact.Request model, string commonDefendantId)
        {
            UploadFile(commonDefendantId);
            var files = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantId);
            var file = files.Single();

            model.Description = file.Description;
            model.Id = file.Id;
        }

        public static string CreateCommonDefendant()
        {
            var input = new CommonDefendantReactModel();
            CommonDefendants_React.Common.SetRequiredFields(input);

            var permissionBefore = SubcutaneousControllerTools.CurrentUserHasPermissionToCall<CommonDefendantsReactController>(x=>x.Create(null));
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<CommonDefendantsReactController>(x=>x.Create(null));
            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            if (!permissionBefore)
            {
                SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<CommonDefendantsReactController>(x=>x.Create(null));
            }
            return createResult.Id;
        }

        public static void SetRequiredFields(ReferenceFileReactModel model, string commonDefendantId=null)
        {
            if (commonDefendantId is null)
            {
                commonDefendantId = CreateCommonDefendant();
            }
            UploadFile(commonDefendantId);
            var files = SubcutaneousCommonDefendantFilesReactControllerWrapper.List(commonDefendantId);
            var file = files.Single();

            model.Description = file.Description;
            model.Id = file.Id;
        }
    }
}

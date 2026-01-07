using System;
using System.IO;

using FluentAssert;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Attorneys_Angular
{
    [TestFixture]
    public class When_asked_to_map_attorney_to_eFileTexas : SubcutaneousIntegrationTestBase
    {
        private const string AttorneysJson = @"{
  ""$type"": ""System.Collections.Generic.List`1[[TexasCourtFiling.Domain.eFileTexas.Attorney, TexasCourtFiling]], mscorlib"",
  ""$values"": [
    {
      ""$type"": ""TexasCourtFiling.Domain.eFileTexas.Attorney, TexasCourtFiling"",
      ""Guid"": ""1fcc1bc2-de75-4160-8d10-bc6944c52d71"",
      ""BarNumber"": ""24015067"",
      ""FirmID"": ""4212519b-3120-4341-9ab1-b04d5b6677a8"",
      ""FirstName"": ""M. Elizabeth"",
      ""LastName"": ""Vaughn"",
      ""MiddleName"": """"
    }
  ]
}";
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.AttorneysController>(c => c.Edit(null));
            var tempDir = IoCUtility.GetInstance<IMediator>().Send(new GetTempPath.Request()).Result;

            var cacheDirectory = IoCUtility.GetInstance<IMediator>().Send(new GetEFileTexasCodeCachePath.Request(tempDir)).Result;
            var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
            fileSystemService.CreateDirectory(cacheDirectory);
            var path = Path.Combine(cacheDirectory, "Attorneys.json");
            Console.WriteLine("populating " + path);
            fileSystemService.DeleteFile(path);
            fileSystemService.Writefile(path, AttorneysJson);
        }
        [Test][Retry(2)]
        public void Should_map_the_attorney()
        {


            var attorney = TestObjects.AnyAttorney;

            var editAttorneyWrapper = Start
                .OnHomePage().Menu().Reference().Attorneys()
                .EditAttorney(attorney.Id)
                .SetEFileTexasAttorneyId("Vaughn");

            editAttorneyWrapper
                .Save()
                .State(
                    x => x.EFileTexasGuid.SelectedValue?.Key.ShouldNotBeNull()
                )
                .ReturnToAttorneyList();
        }
    }
}
using System;
using System.IO;
using System.Linq;
using System.Reflection;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.EFiling.Tests.EFile
{
	public class EFileTestBase : BaseBrowserTestWithCanChangeLookupDataPermission
	{
		private const string TestFileName = "test";
		protected string TestFilePath;
		private string _testFile;

		protected override void AfterEachTest()
		{
			var repository = IoCUtility.GetInstance<IRepository>();
			var @case = repository.GetAll<Case>().FirstOrDefault();
			if (@case is null)
			{
				return;
			}

			var mediator = IoCUtility.GetInstance<IMediator>();
			var directoryStructureForFile = mediator.Send(new GetDirectoryStructureForFile.Request(@case.ControlNumber, @case.DateCreated)).Result;
			var uploadDirectory = IoCUtility.GetInstance<IMediator>().GetApplicationConfigurationSetting(Core.Constants.FilePaths.UploadSuitDocumentsDirectory);
			if (string.IsNullOrEmpty(uploadDirectory))
			{
				throw new Exception(Core.Constants.FilePaths.UploadSuitDocumentsDirectory + " must be defined in the .config file");
			}
// ReSharper disable once AssignNullToNotNullAttribute
			var path = Path.Combine(Path.Combine(uploadDirectory, "TexFilings"), directoryStructureForFile);
			var directory = Path.Combine(path, @case.ControlNumber);
			if (Directory.Exists(directory))
			{
				Directory.Delete(directory, true);
			}
			if (File.Exists(_testFile))
			{
				File.Delete(_testFile);
			}
		}

		protected override void BeforeFirstTest()
		{
			WithPermissionToChangeFilingStatus();
			PopulateCodeCache();
			base.BeforeFirstTest();
		}

		/// <inheritdoc />
		protected override void BeforeEachTest()
		{
			base.BeforeEachTest();

			CurrentUser.Email = "teamcity@mvbalaw.com";
			CurrentUser.EFileTexasPassword = "teamCity";
			CurrentUser.EFileTexasEmail = "teamcity@mvbalaw.com";
			IoCUtility.GetInstance<IRepository>().Save(CurrentUser);
		}

		protected void CreateTestFile(string causeNumber)
		{
			var partialPath = $".\\{TestFileName}_{causeNumber}.pdf";
// ReSharper disable once AssignNullToNotNullAttribute
			_testFile = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);

			TestFilePath = new FileInfo(_testFile).FullName;
			File.WriteAllText(_testFile, "this is a test");
		}

		protected string GetTestFileName(string causeNumber)
		{
			return $"{TestFileName}_{causeNumber}.pdf";
		}
	}
}
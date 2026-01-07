using System.IO;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.RavenDataUpdaters;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Tests.Core.Common.Dataload;

namespace SuitSystem.Tests.Dataload.Dataload
{
    [UsedImplicitly]
	public class ConvertMagnaToMapoutFileTests
	{
		[TestFixture]
		public class MagnaToMapoutFileTests : DataloadTestBase
		{
			private string _dataDir;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "Magna");
				InjectCodesAndStringMatchesIntoRavenDb();
				FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
			}

			private static void InjectCodesAndStringMatchesIntoRavenDb()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0017_AddMagnaCodes>().Update();
			}

			private void Convert(string jurisdictionCode, string ownerFileName, string dataloadFileDate, string maxTaxYearWanted = "2019", [CanBeNull] string fileSuffix=null)
			{
				var dataDir = Path.Combine(_dataDir, jurisdictionCode);
				var zipFile = jurisdictionCode + (fileSuffix ?? "") + ".7z";
                if (!File.Exists(Path.Combine(dataDir, zipFile)))
                {
                    zipFile = jurisdictionCode + ".7z";
                }
				var dataloadDirectory = IoCUtility.GetInstance<IMediator>().Send(new GetDataloadDirectory.Request()).Result;
				var ownerFile = FileTestTools.LoadClientDataIntoMemory(dataDir, ownerFileName, zipFile, dataloadDirectory);

				FileType.Magna.IsMatch(ownerFile).ShouldBeTrue();

				var convertedClientFileInfo = IoCUtility.GetInstance<IMediator>().Send(new ConvertMagnaToMapoutFile.Request(jurisdictionCode, dataloadFileDate, ownerFile, maxTaxYearWanted)).Result;

				DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

				var expectedFileName = "mapout_" + jurisdictionCode  + ".expected"+ (fileSuffix is null ? "" : "." + fileSuffix) + ".txt";
				var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);

				DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
			}

			[Test][Retry(2)]
			public void Can_convert_L099()
			{
				Convert("L099", "HARDEMAN", "5/8/2019");
            }

            [Test][Retry(2)]
            public void Can_convert_L099_containing_known_unsupported_record_types()
            {
                Convert("L099", "HARDEMAN", "5/8/2019", fileSuffix:"unsupported");
            }

            [Test][Retry(2)]
            public void Given_IgnoreClientBankruptcyCodes_is_true__should_ignore_client_bankruptcy_info()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L099";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = true;
                mediator.SaveToSqlServer(jurisdiction);

                Convert("L099", "HARDEMAN", "5/8/2019", fileSuffix: "ignore_bankruptcy_codes");
            }

        }
    }
}
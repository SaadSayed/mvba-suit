using System;
using System.IO;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.RavenDataUpdaters;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Tests.Core.Common.Dataload;

using Tests.Fakes;

namespace SuitSystem.Tests.Dataload.Dataload
{
    [UsedImplicitly]
    public class ConvertMavsiToMapoutFileTests
    {
        [TestFixture]
        public class MavsiToMapoutFileTests : DataloadTestBase
        {
            private string _dataDir;

            protected override void Before_First_Test()
            {
                base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "Mavsi");
                Console.Error.WriteLine("dataload test data dir is "+_dataDir);
                InjectCodesAndStringMatchesIntoRavenDb();
                FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
            }

            private static void InjectCodesAndStringMatchesIntoRavenDb()
            {
                IoCUtility.GetInstance<RavenDataUpdater_0036_AddMavsiCodes>().Update();
                IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
            }

            private void Convert(string jurisdictionCode, string dateOfFile, string delinquentYearFile = "LAWDAR", [CanBeNull] string currentYearFile = null, string zipFileName = "L056.7z", string maxTaxYearWanted="2022", [CanBeNull] string fileSuffix = null)
            {
                var dataDir = Path.Combine(_dataDir, jurisdictionCode);
                var dataFile = FileTestTools.LoadClientDataIntoMemory(dataDir, delinquentYearFile, zipFileName: zipFileName);
                string secondaryDataFile = null;
                if (!(currentYearFile is null))
                {
                    secondaryDataFile = FileTestTools.LoadClientDataIntoMemory(dataDir, currentYearFile, zipFileName: zipFileName);
                    FileType.MavsiCurrent.IsMatch(secondaryDataFile).ShouldBeTrue();
                }

                FileType.MavsiDelinquent.IsMatch(dataFile).ShouldBeTrue();
				
                var convertedClientFileInfo = IoCUtility.GetInstance<IMediator>().Send(new ConvertMavsiToMapoutFile.Request(jurisdictionCode, dateOfFile, dataFile, secondaryDataFile, maxTaxYearWanted)).Result;
				
                DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

                var expectedFileName = "mapout_" + jurisdictionCode + ".expected"+(fileSuffix is null ? "" : "." +fileSuffix)+".txt";
                var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);
                DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
            }

            [Test][Retry(2)]
            public void Can_convert_L056()
            {
                Convert("L056", "1/12/2023");
            }

            [Test][Retry(2)]
            public void Can_convert_L056__with_current_year_file()
            {
                Convert("L056", "1/12/2023", delinquentYearFile:"LAWDAR", currentYearFile:"LAWCAR", zipFileName: "L056.7z", fileSuffix:"with_current_year", maxTaxYearWanted:"2022");
            }

            [Test][Retry(2)]
            public void Can_convert_L056__current_year_file_has_no_dates()
            {
                var systemService = (SystemServiceFake)IoCUtility.GetInstance<ISystemService>();
                systemService.SetCurrentDateTime(new DateTime(2024, 3, 1));
                try
                {
                    Convert("L056", "3/31/2023", delinquentYearFile: "LAWDAR", currentYearFile: "LAWCAR", zipFileName: "L056.current_file_has_no_dates.7z", fileSuffix: "current_file_has_no_dates", maxTaxYearWanted: "2023");
                }
                finally
                {
                    systemService.SetCurrentDateTime(null);
                }
            }

        }
    }
}
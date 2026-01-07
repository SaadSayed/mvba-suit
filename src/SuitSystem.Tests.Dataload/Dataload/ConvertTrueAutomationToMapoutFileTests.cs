using System;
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
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Tests.Core.Common.Dataload;

// ReSharper disable IdentifierTypo

namespace SuitSystem.Tests.Dataload.Dataload
{
    [UsedImplicitly]
	public class ConvertTrueAutomationToMapoutFileTests
	{

		[TestFixture]
		public class TrueAutomationToMapoutFileTests : DataloadTestBase
		{
			private string _dataDir;

			protected override void Before_First_Test()
			{
				base.Before_First_Test();
                nameof(UnitOfWork.UpdateTouchedEntities).TryGetBoolFromSessionStorage(true);
                _dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "TrueAutomation");
				Console.Error.WriteLine("dataload test data dir is "+_dataDir);
				InjectCodesAndStringMatchesIntoRavenDb();
				FileTestTools.LoadClientDataIntoMemory(PathUtility.SuitSystemWeb, "USZipCodes.txt");
			}

			private static void InjectCodesAndStringMatchesIntoRavenDb()
			{
				IoCUtility.GetInstance<RavenDataUpdater_0004_AddTrueAutomationCodes>().Update();
				IoCUtility.GetInstance<RavenDataUpdater_0005_AddAddressCorrectionStrings>().Update();
			}

			private void Convert(string jurisdictionCode, string dateOfFile, string clientDataFileName = "coll_dat.txt", [CanBeNull] string clientSecondaryFileName = null, string zipFileName = "coll_dat.7z", string maxTaxYearWanted="2017", [CanBeNull] string fileSuffix = null)
			{
				var dataDir = Path.Combine(_dataDir, jurisdictionCode);
				var dataFile = FileTestTools.LoadClientDataIntoMemory(dataDir, clientDataFileName, zipFileName: zipFileName);
				string secondaryDataFile = null;
				if (!(clientSecondaryFileName is null))
				{
					secondaryDataFile = FileTestTools.LoadClientDataIntoMemory(dataDir, clientSecondaryFileName, zipFileName: zipFileName);
					FileType.TrueAutomation.IsMatch(secondaryDataFile).ShouldBeTrue();
				}

				FileType.TrueAutomation.IsMatch(dataFile).ShouldBeTrue();
				
				var convertedClientFileInfo = IoCUtility.GetInstance<IMediator>().Send(new ConvertTrueAutomationToMapoutFile.Request(jurisdictionCode, dateOfFile, dataFile, secondaryDataFile, maxTaxYearWanted)).Result;
				
				DataloadFileTools.DisplayNonInfoMessages(convertedClientFileInfo.Notification);

				var expectedFileName = "mapout_" + jurisdictionCode + ".expected"+ (fileSuffix is null ? "" : "." + fileSuffix) + ".txt";
				var expectedFilePath = DataloadFileTools.LoadExpectedMapoutFileIntoMemory(expectedFileName, dataDir);
				DataloadFileTools.CompareMapoutFiles(expectedFilePath, convertedClientFileInfo.MapoutFileName, dataDir, expectedFileName, fileSuffix);
			}


			[Test][Retry(2)]
			public void Can_convert_L007C2()
			{
				Convert("L007C2", "5/2/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L014()
			{
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L014";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientSuitCauseNumber = false;
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                mediator.SaveToSqlServer(jurisdiction);

                Convert("L014", "10/3/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L021()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L021";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L021", "9/14/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L022()
			{
				Convert("L022", "11/5/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L025AD()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L025AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L025AD", "10/2/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L027AD()
			{
				Convert("L027AD", "8/1/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L029AD()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L029AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L029AD", "8/14/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L037AD()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L037AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L037AD", "11/5/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L037AD_with_embedded_newlines()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L037AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L037AD", "11/5/2022", "L037ADNov_coll_dat.txt", zipFileName: "L166.embedded_newlines.7z", fileSuffix:"embedded_newlines");
			}

			[Test][Retry(2)]
			public void Can_convert_L046()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L046";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L046", "10/12/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L050()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L050";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L050", "10/09/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L109()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L109";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L109", "11/05/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L109AD()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L109AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L109AD", "11/05/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L133S1()
			{
				Convert("L133S1", "7/02/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L166__single_file()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L166";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L166", "10/03/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L166__with_secondary_file()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L166";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L166", "9/17/2019", clientDataFileName:"coll_dat current AUG 2019.txt", clientSecondaryFileName:"coll_dat DELINQ AUG 2019.txt", zipFileName:"L166.with_secondary.7z", fileSuffix:"with_secondary", maxTaxYearWanted:"2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L176()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L176";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L176", "7/05/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L176S1()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L176S1";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L176S1", "11/05/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L193()
			{
				Convert("L193", "07/02/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L193S1()
			{
				Convert("L193S1", "5/24/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L193S2()
			{
				Convert("L193S2", "5/24/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L209AD()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L209AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = false;
                Convert("L209AD", "7/10/2018");
			}

			[Test][Retry(2)]
			public void Can_convert_L221AD()
			{
				Convert("L221AD", "10/09/2018");
			}

            [Test][Retry(2)]
            public void Given_IgnoreClientBankruptcyCodes_is_true__should_ignore_client_bankruptcy_info()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                const string jurisdictionCode = "L209AD";
                var jurisdiction = mediator.GetJurisdiction(jurisdictionCode);
                jurisdiction.IgnoreClientBankruptcyCodes = true;
                mediator.SaveToSqlServer(jurisdiction);

                Convert("L209AD", "7/10/2018", fileSuffix: "ignore_bankruptcy_codes");
            }
        }
	}
}
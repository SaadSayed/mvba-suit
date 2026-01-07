using System;
using System.IO;
using System.Linq;

using FluentBrowserAutomation;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Tests.Core.Fakes;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

using CountyTests = SuitSystem.Web.UI.EFiling.Tests.Flaky.RenderAndNavigationTests.Reference.Suit.Counties.CountyTests;

namespace SuitSystem.Web.UI.EFiling.Tests.AAA
{
    [AttributeUsage(AttributeTargets.Method)]
    public class TestSuiteSetUpAttribute : Attribute
    {
    }

    [TestFixture]
    public class FirstTest : BrowserTestBase
    {
        [Test][Retry(2)]
        [TestSuiteSetUp]
        public void Bootstrap_the_db()
        {
            FakeEFMClient.WriteAttorneysJson();
            // do not delete this test
            // it must be the first test run

            var messageDirectory = PathUtility.SuitMessages;
            // use this to verify that messages don't contain bad data. messages must be processed before the case, etc. are deleted.
            Console.WriteLine("Message directory is " + messageDirectory);
            var errorFiles = Directory.GetFiles(Path.Combine(messageDirectory, "errors"));
            if (errorFiles.Any())
            {
                foreach (var file in errorFiles)
                {
                    File.Delete(file);
                }
            }

            // ReSharper disable once AssignNullToNotNullAttribute
            var files = Directory.GetFiles(messageDirectory, "*" + Core.Messaging.Constants.MessageHeaderFileExtension);
            foreach (var file in files)
            {
                File.Delete(file);
            }

            // ReSharper disable once AssignNullToNotNullAttribute
            files = Directory.GetFiles(messageDirectory, "*" + Core.Messaging.Constants.MessageDataFileExtension);
            foreach (var file in files)
            {
                File.Delete(file);
            }

            var mediator = IoCUtility.GetInstance<IMediator>();
            var settings = mediator.TryGetEFileTexasSettings() ?? new EFileTexasSettings();
            settings.EFilingApi = EFilingApi.USLegalPro;
            mediator.SaveToSqlServer(settings);

            var paymentAccounts = mediator.Send(new GetEFileTexasPaymentAccounts.Request()).Result; // uses settings.EFilingApi
            if (!(paymentAccounts.Item1?.FirstOrDefault()?.AccountName is null))
            {
                settings.PaymentAccountGuid = paymentAccounts.Item1.First(x => x.AccountName.Contains("waiver")).Guid;
                mediator.SaveToSqlServer(settings);
            }

            IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage = settings.EFilingApi != EFilingApi.USLegalPro;

            if (settings.EFilingApi == EFilingApi.EFileTexas && !IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
            {
                Console.WriteLine("Populating efile code cache");
                var counties = mediator.GetAllCounties().ToList();
                var wantedCountyNames = new[]
                {
                    CountyTests.WhenAskedToSetUpDataEFileTexasConfiguration.CountyName, // anderson
                    Flaky.ApiTests.Reference.Suit.StateCourts.StateCourtTests.WhenAskedToSetUpDataEFileTexasConfiguration.County2Name, // gregg
                    "Williamson" // used as switch county when drop down lists misbehave
                };

                var wantedCounties = counties.Where(x => wantedCountyNames.Contains(x.Name)).ToList();
                var efileTexasCourts = mediator.Send(new GetEFileTexasCourtList.Request(EFileTexasFilingType.Both)).Result.Item1;
                if (!(efileTexasCourts is null))
                {
                    foreach (var county in wantedCounties)
                    {
                        county.EFilingApi = settings.EFilingApi;
                        mediator.SaveToSqlServer(county);
                        Console.WriteLine("Populating efile codes for county " + county.Name);
                        foreach (var court in efileTexasCourts.Where(x => x.Name.Contains(county.Name)))
                        {
                            Console.WriteLine("-- Populating efile codes for court " + court.Name);
                            mediator.Send(new EnsureCodesAreCachedForCourt.Request(court.Code, county)).Wait();

                        }
                    }
                }
            }

            var legalDocuments = mediator.GetAllLegalDocuments();

            var citation = legalDocuments.Where(x => x.Name == DocumentType.Citation.Description).ToList();
            if (!citation.Any())
            {
                WithPermissionToChangeLookupData();

                Start.OnHomePage()
                    .Menu().Reference().LegalDocuments()
                    .AddNew()
                    .UiState(
                        x => x.DropDownListWithLabel("Document Type:").SetTo(DocumentType.Citation.Description),
                        x => x.WaitUntil(y => !x.InputWithLabel("Name:").HasTextValue(""), errorMessage: "wait for name to populate"),
                        x => x.InputWithId("baseFileName").SetTo("cit"),
                        x => x.CheckBoxWithId("isSuitCaseType").CheckIt(),
                        x => x.CheckBoxWithId("isTaxWarrantCaseType").CheckIt()
                    )
                    .Save();
            }
        }
    }
}
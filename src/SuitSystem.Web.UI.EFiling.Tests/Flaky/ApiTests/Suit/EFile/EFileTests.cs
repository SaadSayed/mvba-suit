using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.UI.EFiling.Tests.EFile;
using SuitSystem.Web.UI.EFiling.Tests.Wrappers.Extensions;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.ApiTests.Suit.EFile
{
	[UsedImplicitly]
	public class EFileTests
	{
		private const string Attorney = "Mary Vaughn";

		[TestFixture]
		public class Given_a_Case1 : EFileTestBase
		{
			private const string CountyName = "Gregg";

			[Test][Retry(2)]
            public void Should_create_a_new_efiling_envelope()
            {
                if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
                {
                    return;
                }
                if (!EnvironmentExtensions.IsProgrammerBox())
                {
                    return;
                }
                WithIsAdminPermission(true);
				WithEFilingEnabled(true);

				var mediator = IoCUtility.GetInstance<IMediator>();
				var attorney = mediator.GetAllAttorneys().FirstOrDefault(x => x.Name == Attorney);
				Assert.That(attorney, Is.Not.Null);

				string controlNumber = null;

				Start.OnHomePage()
					.Menu()
					.Reference()
					.Attorneys()
					.EditAttorney(attorney)
					.SetEFileTexasAttorneyId("Vaughn")
					.Save()

				// drop down list with id 'documentType' does not have option 'Petition'
					.Menu().Reference().Counties()
					.EditCountyWithName(CountyName)
					.OpenCaseConfiguration()
					.EnableEfiling(true)
					.EnableEfilingLink(true)
					.SetUpEFileTexasConfiguration(EFileTexasSettingConstants.CountyCourt, EFileTexasSettingConstants.SuitCaseType2)
					.Menu().Reference().Attorneys()
					.EditAttorney(attorney)
					.SetEFileTexasAttorneyId(Attorney)
					.Save()
					.Menu().Reference().Users()
					.EditUserWithId(CurrentUser)
					.ChangeEFileTexasEmail("abc@abc.com")
					.ChangeEFileTexasPassword("aaa")
					.Save()
					.ReturnToHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFieldsWithCounty(CountyName).Save()
					.ReturnToCaseDetail()
					.Edit()
					.UiState(
						x => controlNumber = x.TextBoxWithId("controlNumber").Text(),
						x => CreateTestFile(controlNumber)
					)
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant().FillMinimalFields().Save().ReturnToCase()
					.EFile()
					.CreateNewFilingEnvelope()
					.AddLeadDocument(TestFilePath)
					.SelectDocument(DocumentType.Petition.Description)
					.SelectAttorney(attorney.Name)
					.UploadLeadDocument()
					.VerifyLeadDocument(GetTestFileName(controlNumber));
			}
		}

		[TestFixture]
		public class Given_a_Case2 : EFileTestBase
		{
			private const string CountyName = "Anderson";

            [Test][Retry(2)]
            [Explicit("Gregg doesn't appear to have a document type that allows attachments anymore")]
            public void Should_create_a_new_efiling_envelope_with_attachment()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var attorney = mediator.GetAllAttorneys().FirstOrDefault(x => x.Name == Attorney);
				Assert.That(attorney, Is.Not.Null);

				string controlNumber = null;
				Start.OnHomePage()
					.Menu().Reference().Counties()
					.EditCountyWithName(CountyName)
					.OpenCaseConfiguration()
					.EnableEfiling(true)
					.EnableEfilingLink(true)
					.SetUpEFileTexasConfiguration(EFileTexasSettingConstants.CountyCourt, EFileTexasSettingConstants.SuitCaseType2)
					.Menu().Reference().Attorneys()
					.EditAttorney(attorney)
					.SetEFileTexasAttorneyId(Attorney)
					.Save()
					.Menu().Reference().Users()
					.EditUserWithId(CurrentUser)
					.ChangeEFileTexasEmail("abc@abc.com")
					.ChangeEFileTexasPassword("aaa")
					.Save()
					.ReturnToHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFieldsWithCountyAndSigningAttorney(CountyName, attorney.Name).Save()
					.ReturnToCaseDetail()
					.Edit()
					.UiState(
						x => controlNumber = x.TextBoxWithId("controlNumber").Text(),
						x => CreateTestFile(controlNumber)
					)
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant().FillMinimalFields().Save().ReturnToCase()
					.EFile()
					.CreateNewFilingEnvelope()
					.AddLeadDocument(TestFilePath)
					.SelectDocument(DocumentType.Petition.Description)
					.UploadLeadDocument()
					.AddAttachment(TestFilePath)
					.SelectDocument(EFileTexasSettingConstants.DocumentSecurity) // depends on the court, etc.
					.UploadSupportingDocuments()
					.VerifyLeadDocumentAndAttachment();
			}
		}

		[TestFixture]
		public class Given_a_Case_with_an_efiling_envelope : EFileTestBase
		{
			private const string CountyName = "Gregg";

			[Test][Retry(2)]
            public void Should_be_able_to_delete_an_efiling_envelope()
            {
                if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
                {
                    return;
                }

                if (!EnvironmentExtensions.IsProgrammerBox())
                {
                    return;
                }
                WithIsAdminPermission(true);
				WithEFilingEnabled(true);

				var mediator = IoCUtility.GetInstance<IMediator>();
				var attorney = mediator.GetAllAttorneys().FirstOrDefault(x => x.Name == Attorney);
				Assert.That(attorney, Is.Not.Null);

				string controlNumber = null;
				Start.OnHomePage()
					.Menu().Reference().Counties()
					.EditCountyWithName(CountyName)
					.OpenCaseConfiguration()
					.EnableEfiling(true)
					.EnableEfilingLink(true)
					.SetUpEFileTexasConfiguration(EFileTexasSettingConstants.CountyCourt, EFileTexasSettingConstants.SuitCaseType2)
					.Menu().Reference().Attorneys()
					.EditAttorney(attorney)
					.SetEFileTexasAttorneyId(Attorney)
					.Save()
					.Menu().Reference().Users()
					.EditUserWithId(CurrentUser)
					.ChangeEFileTexasEmail("abc@abc.com")
					.ChangeEFileTexasPassword("aaa")
					.Save()
					.ReturnToHomePage()
					.Suits()
					.CreateNewCase().FillMinimalFieldsWithCounty("Gregg").Save()
					.ReturnToCaseDetail()
					.Edit()
					.UiState(
						x => controlNumber = x.TextBoxWithId("controlNumber").Text(),
						x => CreateTestFile(controlNumber)
					)
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant().FillMinimalFields().Save().ReturnToCase()
					.EFile()
					.CreateNewFilingEnvelope()
					.AddLeadDocument(TestFilePath)
					.SelectDocument(DocumentType.Petition.Description)
					.SelectAttorney(Attorney)
					.UploadLeadDocument()
					.VerifyLeadDocument(GetTestFileName(controlNumber))
					.DeleteEnvelope();
			}

			[Test][Retry(2)]
            public void Should_delete_an_existing_efiling()
            {
                if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
                {
                    return;
                }
                if (!EnvironmentExtensions.IsProgrammerBox())
                {
                    return;
                }
                WithIsAdminPermission(true);
				WithEFilingEnabled(true);

				var mediator = IoCUtility.GetInstance<IMediator>();
				var attorney = mediator.GetAllAttorneys().FirstOrDefault(x => x.Name == Attorney);
				Assert.That(attorney, Is.Not.Null);

				string controlNumber = null;
				Start.OnHomePage()
					.Menu().Reference().Counties()
					.EditCountyWithName(CountyName)
					.OpenCaseConfiguration()
					.EnableEfiling(true)
					.EnableEfilingLink(true)
					.SetUpEFileTexasConfiguration(EFileTexasSettingConstants.CountyCourt, EFileTexasSettingConstants.SuitCaseType2)
					.Menu().Reference().Attorneys()
					.EditAttorney(attorney)
					.SetEFileTexasAttorneyId(Attorney)
					.Save()
					.Menu().Reference().Users()
					.EditUserWithId(CurrentUser)
					.ChangeEFileTexasEmail("abc@abc.com")
					.ChangeEFileTexasPassword("aaa")
					.Save()
					.ReturnToHomePage()
					.Suits()
					.CreateNewCase().FillMinimalFieldsWithCounty("Gregg").Save()
					.ReturnToCaseDetail()
					.Edit()
					.UiState(
						x => controlNumber = x.TextBoxWithId("controlNumber").Text(),
						x => CreateTestFile(controlNumber)
					)
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant().FillMinimalFields().Save().ReturnToCase()
					.EFile()
					.CreateNewFilingEnvelope()
					.AddLeadDocument(TestFilePath)
					.SelectDocument(DocumentType.Petition.Description)
					.SelectAttorney(attorney.Name)
					.UploadLeadDocument()
					.DeleteFiling();
			}
		}

	}
}
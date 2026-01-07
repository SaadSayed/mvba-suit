using System;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Miscellaneous
{
	[TestFixture]
	public class GenerateWritOfExecutionTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_active_defendants_and_plaintiffs()
		{
			const int taxCalculationMonth = 5;
			const int taxCalculationYear = 2011;
			const int taxYear = 2009;

			var dateTime = new DateTime(2016, 11, 1);
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(dateTime);

			var subjurisdiction =TestObjects.AnySubjurisdiction;

			var afterJudgment = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectJudgment()
				.Select(DocumentType.Judgment)
				.GotoGenerationDetails()
				.Set(x => x.TaxCalculationMonth.SelectedValue = GetMonthsDropDownList.GetItem(taxCalculationMonth))
				.Set(x => x.TaxCalculationYear = taxCalculationYear)
				.Set(x => x.SignYear = 2011)
				.Generate()
				.ReturnToCase();

			ClearRavenDbMessageQueue();

			afterJudgment.GotoGenerateDocuments()
				.SelectSuitMiscellaneous()
				.Select(DocumentType.WritOfExecution)
				.GotoGenerationDetails()
				.Generate();

			VerifyCreatedMessages();
		}

		private static void VerifyCreatedMessages()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<TaxWarrantTemplateData>("Subcutaneous/DocumentGeneration/TestData/writ_of_execution.json");
		}
	}
}
using System;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.TaxWarrant
{
	[TestFixture]
	public class GenerateNoticeOfSheriffsSaleTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2013, 1, 18));
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
			        .NewTaxWarrant()
			        .Save()
                    .ReturnToCase()
			        ._AddTractWithPropertyAccountAndReturnToCase()
			        ._AddTractWithPropertyAccountAndReturnToCase()
			        ._AddPlaintiffAndReturnToCase()
			        ._AddDefendantAndReturnToCase()
			        .GotoGenerateDocuments()
			        .SelectTaxWarrant()
			        .Select(DocumentType.PersonalPropertyTaxWarrantNoticeOfSheriffsSale)
			        .GotoGenerationDetails()
			        .Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<TaxWarrantTemplateData>("Subcutaneous/DocumentGeneration/TestData/notice_of_sheriffs_sale.json");
		}
	}
}
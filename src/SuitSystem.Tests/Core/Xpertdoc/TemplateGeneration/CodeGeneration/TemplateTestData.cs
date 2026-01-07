using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using NUnit.Framework;

using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using PathUtility = SuitSystem.Tests.Core.Common.PathUtility;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.CodeGeneration
{
	[TestFixture]
	[Explicit]
	public class DirectoryFileTests
	{
		[Test][Retry(2)]
		public void GetAllFilesInADirectory()
		{
			var fileNames = Directory.GetFiles(@"D:\projects\Enterprise\WorkingCopy\src\Templates\", "*.docx");
			Console.WriteLine(fileNames.Select(Path.GetFileName).Join("', '"));
		}
	}

	public class TemplateTestData
	{
		public static CauseListTemplateData PopulateCauseListTemplateData()
		{
			var templateData = new CauseListTemplateData
				                   {
					                   Courts = TestData.PopulateCourts()
				                   };
			return templateData;
		}

		public static NewCaseTemplateData PopulateCitationByPostingTemplateData()
		{
			return PopulateTemplateData<NewCaseTemplateData>("CitationByPostingTemplateData");
		}

		public static NewCaseTemplateData PopulateCitationTemplateData()
		{
			return PopulateTemplateData<NewCaseTemplateData>();
		}

		public static DefendantModelForTemplates PopulateDefendantServiceDescriptionSubTemplateData()
		{
			return new DefendantModelForTemplates
				       {
					       ServiceDescription = "service description",
					       ServicePartyDescription = "service party description"
				       };
		}

		public static DismissalAndReleaseTemplateData PopulateDismissalTemplateData()
		{
			return PopulateTemplateData<DismissalAndReleaseTemplateData>();
		}

		public static JudgmentTemplateData PopulateJudgmentTemplateData()
		{
			return PopulateTemplateData<JudgmentTemplateData>();
		}

		public static NewCaseTemplateData PopulateLisPendensTemplateData()
		{
			return PopulateTemplateData<NewCaseTemplateData>();
		}

		public static DismissalAndReleaseTemplateData PopulatePartialDismissalTemplateData()
		{
			return PopulateTemplateData<DismissalAndReleaseTemplateData>();
		}

		public static NewCaseTemplateData PopulatePetitionTemplateData()
		{
			return PopulateTemplateData<NewCaseTemplateData>();
		}

		public static NewCaseTemplateData PopulatePleaOfInterventionTemplateData()
		{
			return PopulateTemplateData<NewCaseTemplateData>();
		}

		private static T PopulateTemplateData<T>()
		{
			return PopulateTemplateData<T>(typeof(T).Name);
		}

		private static T PopulateTemplateData<T>(string fileName)
		{
			var templatesDir = PathUtility.FindDirectory(@"CodeGeneration\TestData");
			var testDataPath = Path.Combine(templatesDir, fileName + ".json");
			var citationTemplateData = JsonReaderWriter.DeserializeFromJsonFile<T>(testDataPath);
			return citationTemplateData;
		}
	}

	public static class TestData
	{
		public static List<CaseModelForTemplates> PopulateCases()
		{
			return new List<CaseModelForTemplates>
				       {
					       new CaseModelForTemplates
						       {
							       TitleResearchFees = 1.0m,
							       DefendantStyling = "Defendant Styling",
							       ControlNumber = "345",
							       PlaintiffStyling = "Plaintiff Styling"
						       }
				       };
		}

		public static List<CourtModelForTemplates> PopulateCourts()
		{
			return new List<CourtModelForTemplates>
				       {
					       new CourtModelForTemplates
						       {
							       CaseCountyName = "McLennan",
							       CourtDescription = "220th District Court",
							       Cases = PopulateCases()
						       }
				       };
		}
	}
}
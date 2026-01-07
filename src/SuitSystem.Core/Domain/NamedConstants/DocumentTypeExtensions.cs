using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public static class DocumentTypeExtensions
	{
		public static int GetDocumentTypeExecutionOrder(Type type)
		{
			// see file: TemplateGenerationStepTypeInterfaces.cs

			if (typeof(ITemplateDataMappingStep).IsAssignableFrom(type))
			{
				return 1;
			}

			if (typeof(IPreVerificationTemplateGenerationStep).IsAssignableFrom(type))
			{
				return 2;
			}
			if (typeof(IVerifyTemplateGenerationStep).IsAssignableFrom(type))
			{
				return 3;
			}

			if (typeof(IPostVerificationTemplateGenerationStep).IsAssignableFrom(type))
			{
				return 4;
			}

			if (typeof(ITemplateGenerationStep).IsAssignableFrom(type))
			{
				return 5;
			}

			if (typeof(IPostTemplateGenerationStep).IsAssignableFrom(type))
			{
				return 6;
			}

			if (typeof(IAsyncPostTemplateGenerationStep).IsAssignableFrom(type))
			{
				return 7;
			}
			throw new ArgumentException("Don't know what order a document step of type "+type.Name+" should be run in.");
		}

		public static bool AddCoPlaintiffAmountSummary(this DocumentType documentType, CommonCoPlaintiff coPlaintiff)
		{
			return documentType.AddCoPlaintiffs(coPlaintiff) && coPlaintiff.ScheduleDisplayType == ScheduleDisplayType.ShowOnTractAndTotal;
		}

		public static bool AddCoPlaintiffAmountSummaryTotals(this DocumentType documentType, CommonCoPlaintiff coPlaintiff)
		{
			return documentType.AddCoPlaintiffs(coPlaintiff) && (coPlaintiff.ScheduleDisplayType == ScheduleDisplayType.ShowInTotal || coPlaintiff.ScheduleDisplayType == ScheduleDisplayType.ShowOnTractAndTotal);
		}

		public static bool AddCoPlaintiffs(this DocumentType documentType, CommonCoPlaintiff coPlaintiff)
		{
			if ((documentType == DocumentType.Petition ||
			     documentType == DocumentType.PleaOfIntervention ||
			     documentType == DocumentType.Citation ||
			     documentType == DocumentType.CitationByPosting)
			    && coPlaintiff.IncludeInPetition)
			{
				return true;
			}
			if ((documentType == DocumentType.Judgment ||
			     documentType == DocumentType.AbstractOfJudgment ||
			     documentType == DocumentType.OrderOfSale)
			    && coPlaintiff.IncludeInJudgment)
			{
				return true;
			}
			if ((documentType.Category == DocumentCategory.PreSuitLetters ||
			     documentType.Category == DocumentCategory.SuitLetters ||
			     documentType.Category == DocumentCategory.NoticeOfTrial)
			    && coPlaintiff.IncludeInLetters)
			{
				return true;
			}
			return false;
		}

		public static DocumentType GetDocumentType(this DocumentType documentType, JudgmentType judgmentType)
		{
			if (documentType.Category == DocumentCategory.NoticeOfTrial)
			{
				if (judgmentType == JudgmentType.CourtCostsJudgment)
				{
					return DocumentType.SuitNoticeOfTrialCourtCostsWithAmountsLetter;
				}
				if (judgmentType == JudgmentType.TakeNothingJudgment)
				{
					return DocumentType.None;
				}
			}
			if (!(judgmentType is null) && documentType == DocumentType.Judgment)
			{
				return judgmentType.DocumentType;
			}
			return documentType;
		}

        [NotNull]
        public static List<Defendant> GetSelectedDefendants(this DocumentType documentType, Case @case, TemplateAggregateListContainer templateAggregateListContainer, bool generateAll)
		{
			if (documentType.UserSelectsDefendants)
			{
				return documentType.GetSelectedDefendantsForTemplate(templateAggregateListContainer, @case, generateAll)
				                   .OrderBy(x => x.DisplayOrderNumber)
				                   .ToList();
			}
            // ReSharper disable once AssignNullToNotNullAttribute
            return null; // intentional break, change DocumentType to match template usage
		}

		public static List<Tract> GetSelectedTracts(this DocumentType documentType, Case @case, TemplateAggregateListContainer templateAggregateListContainer, bool generateAll, Sale sale)
		{
			List<Tract> tracts = null;
			if (documentType.UserSelectsTracts)
			{
				tracts = documentType
					.GetSelectedTractSource.GetTractsForTemplate(templateAggregateListContainer, @case, generateAll, sale)
					.OrderBy(x => x.DisplayOrderNumber)
					.ToList();
			}
			return tracts; // intentional break, change DocumentType to match template usage
		}

		public static bool HideMarketValue(this DocumentType documentType)
		{
			return documentType == DocumentType.Citation ||
			       documentType == DocumentType.CitationByPosting ||
			       documentType == DocumentType.CitationByPublication ||
			       documentType == DocumentType.Petition ||
				   documentType == DocumentType.PleaOfIntervention;
		}

		public static bool IncludeIntervenorTaxes(this DocumentType documentType)
		{
			return documentType.TaxRecordSource == TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource;
		}
	}
}
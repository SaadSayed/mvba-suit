using System;
using System.Collections.Generic;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	public class DocumentGenerationStepResult
	{
        public BankruptcyCase BankruptcyCase { get; set; }

		public Case Case { get; set; }
		public Claimant Claimant { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public IReadOnlyList<Defendant> Defendants { get; set; } = new List<Defendant>();
        public DocumentType DocumentType { get; set; }
		public Notification Result { get; set; } = Notification.Empty;
    }

	public static class DocumentGenerationStepResultListExtensions
	{
		public static IList<DocumentGenerationStepResult> AddSuccesses(this IEnumerable<DocumentGenerationStepResult> results, BankruptcyCase @case, Claimant claimant, IEnumerable<DocumentType> documentTypes)
		{
			var toReturn = new List<DocumentGenerationStepResult>();

            // ReSharper restore SuggestBaseTypeForParameter
			var lookup = results
				.Where(x => !x.Result.IsValid)
                .GroupBy(x=> GetKey(x.BankruptcyCase, x.Claimant.ToNonNull(), x.DocumentType))
				.ToDictionary(x => x.Key, x => x.First());
			foreach (var documentType in documentTypes)
			{
				if (!lookup.TryGetValue(GetKey(@case, claimant.ToNonNull(), documentType), out var result))
				{
					toReturn.Add(new DocumentGenerationStepResult
						             {
							             BankruptcyCase = @case,
							             Claimant = claimant,
							             DocumentType = documentType
						             });
				}
				else
				{
					toReturn.Add(result);
				}
			}
			return toReturn;

            // ReSharper disable SuggestBaseTypeForParameter
            string GetKey(BankruptcyCase c, Claimant cl, DocumentType d) => c.Id + "|" + cl.Id + "|" + d.Key;
        }

		public static IList<DocumentGenerationStepResult> AddSuccesses(this IEnumerable<DocumentGenerationStepResult> results, IEnumerable<DocumentType> documentTypes)
		{
			var toReturn = new List<DocumentGenerationStepResult>();
			var lookup = results
				.Where(x => !x.Result.IsValid)
				.ToDictionary(x => x.DocumentType.Key);
			foreach (var documentType in documentTypes)
			{
				if (!lookup.TryGetValue(documentType.Key, out var result))
				{
					toReturn.Add(new DocumentGenerationStepResult
						             {
							             DocumentType = documentType
						             });
				}
				else
				{
					toReturn.Add(result);
				}
			}
			return toReturn;
		}

		public static IList<DocumentGenerationStepResult> AddSuccesses(this IEnumerable<DocumentGenerationStepResult> results, IList<DocumentType> documentTypes, IEnumerable<Case> cases)
		{
			var toReturn = new List<DocumentGenerationStepResult>();

            // ReSharper restore SuggestBaseTypeForParameter
			var lookup = results
				.Where(x => !x.Result.IsValid)
				.ToDictionary(x => GetKey(x.Case, x.DocumentType));
			foreach (var @case in cases)
			{
				foreach (var documentType in documentTypes)
				{
					var documentTypeBasedOnJudgmentType = documentType.GetDocumentType(@case.JudgmentType);
					var docType = documentTypeBasedOnJudgmentType == DocumentType.None ? documentType : documentTypeBasedOnJudgmentType;

					if (!lookup.TryGetValue(GetKey(@case, docType), out var result))
					{
						toReturn.Add(new DocumentGenerationStepResult
							             {
								             Case = @case,
											 DocumentType = docType
							             });
					}
					else
					{
						toReturn.Add(result);
					}
				}
			}
			return toReturn;

            // ReSharper disable SuggestBaseTypeForParameter
            string GetKey(Case c, DocumentType d) => c.Id + "|" + d.Key;
        }
	}
}
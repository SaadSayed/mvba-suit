using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class JudgmentType : NamedConstant<JudgmentType>
	{
		public static readonly JudgmentType CourtCostsJudgment = new JudgmentType("courtcostsjudgment", "Court Costs Judgment", "Court Costs Judgment Taken", "Court Costs Only", 3, DocumentType.CourtCostsJudgment, SuitCaseEventType.CourtCostsJudgmentTaken);
		[DefaultKey]
		public static readonly JudgmentType Judgment = new JudgmentType("judgment", "Judgment", "Judgment Taken", "", 1, DocumentType.Judgment, SuitCaseEventType.JudgmentTaken);
		public static readonly JudgmentType TakeNothingJudgment = new JudgmentType("takenothingjudgment", "Take Nothing Judgment", "Take Nothing Judgment Taken", "Take Nothing Judgment", 2, DocumentType.TakeNothingJudgment, SuitCaseEventType.TakeNothingJudgmentTaken);

		private JudgmentType(string key, string description, string displayDescription, string templateDescription, int displayOrderNumber, DocumentType documentType, SuitCaseEventType caseEventType)
		{
			Description = description;
			DisplayDescription = displayDescription;
			TemplateDescription = templateDescription;
			DisplayOrderNumber = displayOrderNumber;
			DocumentType = documentType;
			CaseEventType = caseEventType;
			Add(key, this);
		}

		public SuitCaseEventType CaseEventType { get; }

		public string Description { get; }
		public string DisplayDescription { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
		public DocumentType DocumentType { get; }
		public string TemplateDescription { get; }
	}
}
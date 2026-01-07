using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SignatureRepresentationCategoryForMvbaAttorneys : NamedConstant<SignatureRepresentationCategoryForMvbaAttorneys>
	{
		public static readonly SignatureRepresentationCategoryForMvbaAttorneys All = new SignatureRepresentationCategoryForMvbaAttorneys("All", true, true);
		public static readonly SignatureRepresentationCategoryForMvbaAttorneys AllMultiCase = new SignatureRepresentationCategoryForMvbaAttorneys("All - Multi-case", true, true);
		public static readonly SignatureRepresentationCategoryForMvbaAttorneys OnlyMvbaPlaintiffs = new SignatureRepresentationCategoryForMvbaAttorneys("Plaintiff Only", true, false);
		public static readonly SignatureRepresentationCategoryForMvbaAttorneys OnlyMvbaIntervenors = new SignatureRepresentationCategoryForMvbaAttorneys("Intervenor Only", false, true);
		public static readonly SignatureRepresentationCategoryForMvbaAttorneys MultiCase = new SignatureRepresentationCategoryForMvbaAttorneys("Multi-case", true, true);
		public static readonly SignatureRepresentationCategoryForMvbaAttorneys Bankruptcy = new SignatureRepresentationCategoryForMvbaAttorneys("Bankruptcy", false, false);

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
		public bool IncludeMvbaPlaintiffs { get; }
		public bool IncludeMvbaIntervenors { get; }

		private SignatureRepresentationCategoryForMvbaAttorneys(string description, bool includeMvbaPlaintiffs, bool includeMvbaIntervenors)
		{
			Description = description;
			IncludeMvbaPlaintiffs = includeMvbaPlaintiffs;
			IncludeMvbaIntervenors = includeMvbaIntervenors;
			Add(description, this);
		}
	}
	public class SignatureRepresentationCategoryForNonMvbaAttorneys : NamedConstant<SignatureRepresentationCategoryForNonMvbaAttorneys>
	{
		public static readonly SignatureRepresentationCategoryForNonMvbaAttorneys All = new SignatureRepresentationCategoryForNonMvbaAttorneys("Include All External Attorneys", true, true, true);
		public static readonly SignatureRepresentationCategoryForNonMvbaAttorneys ExcludePartyAttorneys = new SignatureRepresentationCategoryForNonMvbaAttorneys("Exclude Only Party Attorneys", false, true, true);
		public static readonly SignatureRepresentationCategoryForNonMvbaAttorneys ExcludePartyAttorneysAndDefendantAnswerAttorneys = new SignatureRepresentationCategoryForNonMvbaAttorneys("Exclude Party Attorneys and Defendant Answer Attorneys", false, false, true);
		public static readonly SignatureRepresentationCategoryForNonMvbaAttorneys ExcludeDefendantAnswerAttorneys = new SignatureRepresentationCategoryForNonMvbaAttorneys("Exclude Only Defendant Answer Attorneys", true, false, true);
		public static readonly SignatureRepresentationCategoryForNonMvbaAttorneys ExcludeAdLitemAttorneys = new SignatureRepresentationCategoryForNonMvbaAttorneys("Exclude Only Ad Litem Attorneys", true, true, false);
		public static readonly SignatureRepresentationCategoryForNonMvbaAttorneys None = new SignatureRepresentationCategoryForNonMvbaAttorneys("Exclude All External Attorneys", false, false, false);

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
		public bool IncludePartyAttorneys { get; }
		public bool IncludeDefendantAttorneys { get; }
		public bool IncludeDefendantAdLitemAttorneys { get; }

		private SignatureRepresentationCategoryForNonMvbaAttorneys(string description, bool includePartyAttorneys, bool includeDefendantAttorneys, bool includeDefendantAdLitemAttorneys)
		{
			Description = description;
			IncludePartyAttorneys = includePartyAttorneys;
			IncludeDefendantAttorneys = includeDefendantAttorneys;
			IncludeDefendantAdLitemAttorneys = includeDefendantAdLitemAttorneys;
			Add(description, this);
		}
	}
}
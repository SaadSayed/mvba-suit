using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;
using MvbaCore.Extensions;

using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public partial class DocumentType : NamedConstant<DocumentType>
	{
		public static readonly DocumentType None = new DocumentType(
			"none",
			"None",
			"None",
			DocumentCategory.None,
			new[] { SuitCaseEventType.DocumentCreated },
			0, 0, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, null, null, true, null, TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.None, 
			null);

        private DocumentType(
			string key, string description, string fileNameSuffix, 
			DocumentCategory category, SuitCaseEventType[] caseEventTypes, 
			int displayOrderNumber, int statisticDisplayOrderNumber, 
			[CanBeNull] Func<TemplateAggregateListContainer, Case, bool, IEnumerable<Defendant>> getSelectedDefendantsForTemplate, 
			[CanBeNull] DocumentTypeTractsForTemplateType getSelectedTractsForTemplate, 
			string templateClassName, DocumentType dependsOn, bool displayOnWeb, 
			IList<DocumentType> includeDocumentTypes, TaxRecordSource taxRecordSource, 
			DefendantSource defendantSource, TractSource tractSource, 
			bool showPartiesInSignatureBlock, SignatureRepresentationCategoryForMvbaAttorneys signatureRepresentationCategoryForMvbaAttorneys, SignatureRepresentationCategoryForNonMvbaAttorneys signatureRepresentationCategoryForNonMvbaAttorneys,
			params Type[] interfaceTypesOfStepsToPerformInOrder)
		{
			Description = description;
		    FileNameSuffix = fileNameSuffix;
			Category = category;
			CaseEventTypes = caseEventTypes;
			DisplayOrderNumber = displayOrderNumber;
			StatisticDisplayOrderNumber = statisticDisplayOrderNumber;
            UserSelectsDefendants = !(getSelectedDefendantsForTemplate is null);
            GetSelectedDefendantsForTemplate = getSelectedDefendantsForTemplate ?? ((lc, c, b) => new List<Defendant>());
            GetSelectedTractSource = getSelectedTractsForTemplate.OrDefault();
			TemplateClassName = templateClassName;
			DependsOn = dependsOn;
		    DisplayOnWeb = displayOnWeb;
		    IncludeDocumentTypes = includeDocumentTypes;
		    TaxRecordSource = taxRecordSource;
			DefendantSource = defendantSource;
			TractSource = tractSource;
			ShowPartiesInSignatureBlock = showPartiesInSignatureBlock;
			Debug.Assert(!(signatureRepresentationCategoryForMvbaAttorneys is null), "!("+nameof(signatureRepresentationCategoryForMvbaAttorneys) + " is null) is null for "+description);
			SignatureRepresentationCategoryForMvbaAttorneys = signatureRepresentationCategoryForMvbaAttorneys;
			SignatureRepresentationCategoryForNonMvbaAttorneys = signatureRepresentationCategoryForNonMvbaAttorneys;
			Debug.Assert(!(signatureRepresentationCategoryForNonMvbaAttorneys is null), "!(" + nameof(signatureRepresentationCategoryForNonMvbaAttorneys) + " is null) is null for " + description);
			InterfaceTypesOfStepsToPerformInOrder = interfaceTypesOfStepsToPerformInOrder ?? Type.EmptyTypes;
			Add(key, this);
		}

		public SuitCaseEventType[] CaseEventTypes { get; }
		public DocumentCategory Category { get; }
		public DefendantSource DefendantSource { get; }
		public DocumentType DependsOn { get; }
	    public bool DisplayOnWeb { get; }
	    public IList<DocumentType> IncludeDocumentTypes { get; }
	    public string Description { get; }
	    public int DisplayOrderNumber { get; }
		public string FileNameSuffix { get; }
		[NotNull]
        public Func<TemplateAggregateListContainer, Case, bool, IEnumerable<Defendant>> GetSelectedDefendantsForTemplate { get; }
		[NotNull]
        public DocumentTypeTractsForTemplateType GetSelectedTractSource { get; }
        [NotNull]
		public IEnumerable<Type> InterfaceTypesOfStepsToPerformInOrder { get; }
		public int StatisticDisplayOrderNumber { get; }
		public TaxRecordSource TaxRecordSource { get; }
		public string TemplateClassName { get; }
		[NotNull]
		public IEnumerable<Type> TemplateDataMappingSteps
		{
			get { return InterfaceTypesOfStepsToPerformInOrder.Where(x => typeof(ITemplateDataMappingStep).IsAssignableFrom(x)); }
		}

		public TractSource TractSource { get; }
		public bool ShowPartiesInSignatureBlock { get; }
		public SignatureRepresentationCategoryForMvbaAttorneys SignatureRepresentationCategoryForMvbaAttorneys { get; }
		public SignatureRepresentationCategoryForNonMvbaAttorneys SignatureRepresentationCategoryForNonMvbaAttorneys { get; }

		public bool UserSelectsDefendants { get; }
        public bool UserSelectsTracts => GetSelectedTractSource != DocumentTypeTractsForTemplateType.NoUserSelectedTracts;

		public static IEnumerable<Defendant> GetDefendantsForCitationsByPostingFrom(IEnumerable<Defendant> defendants)
		{
			return defendants
				.Where(defendant => defendant.ServiceType == ServiceType.CitationByPosting);
		}

		public static IEnumerable<Defendant> GetDefendantsForCitationsByPublicationFrom(IEnumerable<Defendant> defendants)
		{
			return defendants
				.Where(defendant => defendant.ServiceType == ServiceType.CitationByPublication);
		}

		public static IEnumerable<Defendant> GetDefendantsForCitationsFrom(IEnumerable<Defendant> defendants)
		{
			return defendants
				.Where(defendant => defendant.ServiceType != ServiceType.NoService)
				.Where(defendant => defendant.ServiceType != ServiceType.CitationByPosting)
				.Where(defendant => defendant.ServiceType != ServiceType.CitationByPublication)
				.Where(defendant => !(defendant.MailingAddress is null) || !(defendant.ServiceAddress is null));
		}

		public static IEnumerable<Defendant> GetDefendantsForNoticeOfOrderFrom(IEnumerable<Defendant> defendants)
		{
			return defendants
				.Where(defendant => defendant.ServiceType != ServiceType.NoService)
				.Where(defendant => defendant.ServiceType != ServiceType.CitationByPosting)
				.Where(defendant => defendant.ServiceType != ServiceType.CitationByPublication)
				.Where(defendant => !(defendant.MailingAddress is null) || !(defendant.ServiceAddress is null));
		}

		public static IEnumerable<Defendant> GetDefendantsForRule106From(IEnumerable<Defendant> defendants)
		{
			return defendants
				.Where(defendant => defendant.ServiceType == ServiceType.Rule106);
		}

		public static IEnumerable<Defendant> GetDefendantsForMilitaryServiceAffidavit(IEnumerable<Defendant> defendants)
		{
			return defendants
				.Where(defendant => defendant.DefendantType == SuitDefendantType.Individual)
				.Where(defendant => defendant.ServiceType != ServiceType.NoService)
				.Where(defendant => defendant.ServiceType != ServiceType.CitationByPosting)
				.Where(defendant => defendant.ServiceType != ServiceType.CitationByPublication);
		}

	    public IList<DocumentType> GetIncludedDocumentTypes()
	    {
	        return IncludeDocumentTypes ?? new List<DocumentType>
	        {
	            this
	        };
	    }
	}
}
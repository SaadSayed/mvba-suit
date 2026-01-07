using System;
using System.Collections.Generic;
using System.Linq;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class DismissalAndReleaseTemplateData :
		IHaveAbstractOfJudgmentRecordingInformation,
		IHaveActiveDefendants,
		IHaveAnswers,
		IHaveAttorneys,
		IHaveCountyClerk,
		IHaveFileDate,
		IHaveIsIntervention,
		IHaveJudgmentDate,
		IHaveLisPendensRecordingInformation,
		IHaveMvbaPartyNames,
		IHaveNotaryCounty,
		IHaveParties,
		IHaveSecondaryAttorney,
		IHaveSelectedDefendants,
		IHaveSelectedTracts,
		IHaveSignDate,
		IHaveSigningAttorney,
		IHaveTitleStyling,
		IXpertdocTemplateData
	{
        public bool AnyDefendantNeedsCertificateOfService { get; set; }

		public string AbstractOfJudgmentRecordingInformation { get; set; }
		public IList<DefendantModelForTemplates> ActiveDefendants { get; set; }
		public IList<string> ActiveDefendantDescriptionsWithCapacity { get; set; }
		public IList<string> ActiveDefendantNames { get; set; }
		public string Answers { get; set; }
		public bool HasAnswers { get; set; }
		public IList<AttorneyModelForTemplates> Attorneys { get; set; }
		public DateTime? FileDate { get; set; }
		public bool IsIntervention { get; set; }
		public DateTime? JudgmentDate { get; set; }
		public string LisPendensRecordingInformation { get; set; }
		public IList<string> MvbaIntervenorNames { get; set; } = new List<string>();
        public IList<string> MvbaPartyNames { get; set; } = new List<string>();
        public IList<string> MvbaCollectingForList { get; set; }
		public IList<string> MvbaPlaintiffNames { get; set; } = new List<string>();
        public string NotaryCounty { get; set; }
		public bool HasSelectedDefendants { get; set; }
		public IList<string> SelectedDefendantDescriptionsWithCapacity { get; set; } = new List<string>();
        public IList<string> SelectedDefendantDescriptions { get; set; }
		public IList<string> SelectedDefendantNames { get; set; } = new List<string>();
        public IList<DefendantModelForTemplates> SelectedDefendants { get; set; } = new List<DefendantModelForTemplates>();
        public IReadOnlyList<TractModelForTemplates> SelectedTracts { get; set; } = new List<TractModelForTemplates>();
        public bool HasSelectedTracts { get; set; }
		public string SignDate { get; set; }
		public string SignYear { set; get; }
		public AttorneyModelForTemplates SigningAttorney { get; set; }
		public TitleStylingTemplateData TitleStylingTemplateData { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
		public bool HasSecondaryAttorney { get; set; }
		public AttorneyModelForTemplates SecondaryAttorney { get; set; }
		public ContactDetails ClerkContactDetails { get; set; }
		public string ClerkName { get; set; }
		public bool ClerkHandlesCiteByPost { get; set; }
		public bool IsSuit { get; set; }
		[JsonIgnore]
		public bool HasIntervenors => Intervenors.Any();
		[JsonIgnore]
		public bool HasActualIntervenors => ActualIntervenors.Any();
		[JsonIgnore]
		public bool HasPotentialIntervenors => PotentialIntervenors.Any();
		[JsonIgnore]
		public IList<string> IntervenorNames => Intervenors.Select(x => x.Name).ToList();
		[JsonIgnore]
		public IList<string> ActualIntervenorNames => ActualIntervenors.Select(x => x.Name).ToList();
		[JsonIgnore]
		public IList<string> PotentialIntervenorNames => PotentialIntervenors.Select(x => x.Name).ToList();
		public IList<PartyModelForTemplates> Intervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> ActualIntervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> PotentialIntervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> MvbaIntervenors { get; set; }
		public IList<PartyModelForTemplates> Parties { get; set; }
		public IList<PartyModelForTemplates> PartiesExcludingPotentialIntervenors { get; set; }
		public string PartyType { get; set; }
		public IList<string> PlaintiffNames { get; set; }
		public IList<PartyModelForTemplates> Plaintiffs { get; set; }
		public bool IrsIsAParty { get; set; }
	}
}
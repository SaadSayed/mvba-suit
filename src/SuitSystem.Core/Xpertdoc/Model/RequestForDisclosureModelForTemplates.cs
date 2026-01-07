using System;
using System.Collections.Generic;
using System.Linq;

using Newtonsoft.Json;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class RequestForDisclosureModelForTemplates : IHaveCoPlaintiffs, IHaveParties, IHaveMvbaParties, IHaveSigningAttorney
	{
        public bool AddPageBreak { get; set; } = true;

        public string AttorneyAddress { get; set; }
		public string AttorneyName { get; set; }
		public string CurrentTaxCalculationMonthYear { get; set; }
		public string CurrentTotalDue { get; set; }
		public List<string> DefendantLienHolders { get; set; } = new List<string>();
        public List<string> DefendantPropertyOwners { get; set; } = new List<string>();
        public List<DefendantModelForTemplates> Defendants { get; set; }
		public string DefendantsRepresented { get; set; }
		public bool HasAttorney { get; set; }
		public bool HasDefendantLienHolders { get; set; }
		public bool HasDefendantPropertyOwners { get; set; }
		public string NextTaxCalculationMonthYear { get; set; }
		public string NextTotalDue { get; set; }
		public bool IsSuit { get; set; }
		public string PartyType { get; set; }
		public IList<string> PlaintiffNames => Plaintiffs.Select(x => x.Name).ToList();
		public bool IrsIsAParty { get; set; }
		public IList<PartyModelForTemplates> Plaintiffs { get; set; } = new List<PartyModelForTemplates>();
        public TitleStylingTemplateData TitleStylingTemplateData { get; set; }
		public IReadOnlyList<TractModelForTemplates> Tracts { get; set; } = new List<TractModelForTemplates>();
        public IReadOnlyList<TractModelForTemplates> ActiveTracts { get; set; } = new List<TractModelForTemplates>();
        public bool HasTitleResearchFee { get; set; }
		public string TitleResearchFee { get; set; }
		public List<JurisdictionModelForTemplates> Jurisdictions { get; set; }
		public bool HasJurisdictions { get; set; }
		public string PartyListAsEnglishSentence { get; set; }
		public string PartyListExcludingPotentialIntervenorsAsEnglishSentence { get; set; }
		public string DefendantAddress { get; set; }
		public bool HasNonMvbaClients { get; set; }
		public IList<PartyModelForTemplates> Parties { get; set; }
		public IList<PartyModelForTemplates> PartiesExcludingPotentialIntervenors { get; set; }
		public IList<PartyModelForTemplates> MvbaParties { get; set; }
		public IList<PartyModelForTemplates> MvbaPartiesExcludingPotentialIntervenors { get; set; }
		public IList<PartyModelForTemplates> MvbaActualIntervenors { get; set; }
		public IList<PartyModelForTemplates> MvbaPlaintiffs { get; set; }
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
		public IList<PartyModelForTemplates> Intervenors { get; set; }
		public IList<PartyModelForTemplates> ActualIntervenors { get; set; }
		public IList<PartyModelForTemplates> PotentialIntervenors { get; set; }
		public IList<PartyModelForTemplates> MvbaIntervenors { get; set; }
		public IList<string> CoPlaintiffs { get; set; }
		[JsonIgnore]
		public bool HasCoPlaintiffs => CoPlaintiffs.Any();
		public AttorneyModelForTemplates SigningAttorney { get; set; }
	}
}
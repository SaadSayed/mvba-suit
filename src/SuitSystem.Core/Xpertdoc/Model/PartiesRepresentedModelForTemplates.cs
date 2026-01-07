using System;
using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class PartiesRepresentedModelForTemplates
	{
		private readonly Dictionary<RepresentationType, HashSet<RepresentationParty>> _representations = new Dictionary<RepresentationType, HashSet<RepresentationParty>>();
		private readonly HashSet<DefendantNameAndCitationType> _defendantsServedByCitation = new HashSet<DefendantNameAndCitationType>();

		public void AddPlaintiff(string name, int displayOrder, bool ignoreName)
		{
			Add(RepresentationType.Plaintiff, name, displayOrder, ignoreName:ignoreName);
		}
		public void AddActualIntervenor(string name, int displayOrder, bool ignoreName)
		{
			Add(RepresentationType.ActualIntervenor, name, displayOrder, ignoreName:ignoreName);
		}
		public void AddPotentialIntervenor(string name, int displayOrder, bool ignoreName)
		{
			Add(RepresentationType.PotentialIntervenor, name, displayOrder, ignoreName:ignoreName);
		}
		public void AddCoPlaintiff(string name, int displayOrder)
		{
			Add(RepresentationType.CoPlaintiff, name, displayOrder);
		}
		public void AddAdLitem(string name, int displayOrder)
		{
			Add(RepresentationType.AdLitem, name, displayOrder);
		}
		public void AddDefendant(string name, int displayOrder)
		{
			Add(RepresentationType.Defendant, name, displayOrder);
		}

		public void Add(RepresentationType representationPartyType, string name, int displayOrder, IEnumerable<Defendant> defendantsServedByCitation = null, bool ignoreName = false)
		{
			if (representationPartyType is null)
			{
				return;
			}

			if (!string.IsNullOrEmpty(name) || ignoreName || representationPartyType == RepresentationType.AdLitem)
			{
				if (!_representations.TryGetValue(representationPartyType, out var sameTypeRepresentations))
				{
					sameTypeRepresentations = new HashSet<RepresentationParty>();
					_representations.Add(representationPartyType, sameTypeRepresentations);
				}

				if (ignoreName)
				{
					if (string.IsNullOrEmpty(name))
					{
						name = Guid.NewGuid().ToString();
					}
				}
				var toAdd = new RepresentationParty(name, displayOrder, ignoreName);
				var duplicates = sameTypeRepresentations.Where(x => x.Name == name && x.Ignore == ignoreName).ToList();
				if (!string.IsNullOrEmpty(name) || ignoreName)
				{
					if (!ignoreName && !string.IsNullOrEmpty(name))
					{
						foreach (var item in duplicates)
						{
							sameTypeRepresentations.Remove(item);
						}
					}
					sameTypeRepresentations.Add(toAdd);
				}
			}

			if (!(defendantsServedByCitation is null))
			{
				foreach (var defendant in defendantsServedByCitation)
				{
					_defendantsServedByCitation.Add(new DefendantNameAndCitationType
					                                {
						                                Name = defendant.Name,
														CitationType = defendant.ServiceType.Key
					                                });
				}
			}
		}

		// ReSharper disable once UnusedMember.Global
		// may be used in a Template
		public DefendantNameAndCitationType[] Defendants
		{
			get => _defendantsServedByCitation.ToArray();
			set
			{
				foreach (var defendant in value)
				{
					_defendantsServedByCitation.Add(defendant);
				}
			}
		}

		// ReSharper disable once UnusedMember.Global
		// may be used in a Template
		public DefendantNameAndCitationType[] DefendantsServedByPosting
		{
			get { return _defendantsServedByCitation.Where(x=>x.CitationType == ServiceType.CitationByPosting.Key).ToArray(); }
			set
			{
				foreach (var defendant in value)
				{
					_defendantsServedByCitation.Add(defendant);
				}
			}
		}

		// ReSharper disable once UnusedMember.Global
		// may be used in a Template
		public DefendantNameAndCitationType[] DefendantsServedByPublication
		{
			get { return _defendantsServedByCitation.Where(x=>x.CitationType == ServiceType.CitationByPublication.Key).ToArray(); }
			set {
				foreach (var defendant in value)
				{
					_defendantsServedByCitation.Add(defendant);
				}
			}
		}


		public string GetPartyTypesRepresented(IHaveAttorneyForText attorney)
		{
			var allRepresentations = new HashSet<string>();
			foreach (var representation in _representations.OrderBy(x => x.Key.SortOrder))
			{
				var representationType = representation.Value.Count > 1 ? representation.Key.PluralDescription : representation.Key.SingularDescription;
				allRepresentations.Add(representationType);
			}

			if (!allRepresentations.Any())
			{
				return "";
			}
			var representations = allRepresentations.ToList().CombineAsEnglishSentence().ToUpper();

			var attorneyFor = "";
			var partiesRepresented = "";
			if (representations.Length > 0)
			{
				attorneyFor = representations.StartsWith(RepresentationType.AdLitem.SingularDescription) 
					? "ATTORNEY"
					: attorney.AttorneysForText;
				partiesRepresented = representations;
			}

			var result = attorneyFor;
			if (partiesRepresented.Length > 0)
			{
				if (result.Length > 0)
				{
					result += " ";
				}

				result += partiesRepresented.Trim();
			}
			return result;
		}

		public string GetNamesOfPartiesRepresented(bool includeIntervenors, bool includePotentialIntervenors)
		{
            if (_representations.Count == 0)
			{
				return "";
			}
			var allClients = new HashSet<string>();
			foreach (var client in _representations
				.OrderBy(x=>x.Key.SortOrder)
				.Where(FilterParties)
				.SelectMany(x => x.Value.OrderBy(y=>y.DisplayOrder))
				.Where(x=> !x.Ignore)
				.Select(x => x.Name))
			{
				allClients.Add(client);
			}

			if (allClients.Count == 0)
			{
				return "";
			}

			return allClients.ToList().CombineAsEnglishSentence().Trim();

            bool FilterParties(KeyValuePair<RepresentationType, HashSet<RepresentationParty>> x)
            {
                if (x.Key != RepresentationType.ActualIntervenor && x.Key != RepresentationType.PotentialIntervenor)
                    return true;
                if (includeIntervenors)
                {
                    if (includePotentialIntervenors)
                        return true;
                    if (x.Key != RepresentationType.PotentialIntervenor)
                        return true;
                }
                return false;
            }
        }
	}

	[Serializable]
	public class DefendantNameAndCitationType
	{
		public string Name { get; set; }
		public string CitationType { get; set; }
	}

	public class RepresentationParty : IEquatable<RepresentationParty>
	{
		public RepresentationParty(string name, int displayOrder, bool ignore)
		{
			Name = name;
			DisplayOrder = displayOrder;
			Ignore = ignore;
		}

		public string Name { get; }
		public int DisplayOrder { get; }
		public bool Ignore { get; }

		public bool Equals(RepresentationParty other)
		{
			if (ReferenceEquals(null, other))
			{
				return false;
			}

			if (ReferenceEquals(this, other))
			{
				return true;
			}

			return Name == other.Name;
		}

		public override bool Equals(object obj)
		{
			if (ReferenceEquals(null, obj))
			{
				return false;
			}

			if (ReferenceEquals(this, obj))
			{
				return true;
			}

			if (obj.GetType() != GetType())
			{
				return false;
			}

			return Equals((RepresentationParty)obj);
		}

		public override int GetHashCode()
		{
			return (!(Name is null) ? Name.GetHashCode() : 0);
		}
	}
}
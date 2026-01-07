using System;

using MvbaCore;

namespace SuitSystem.Core.Xpertdoc
{
	[Serializable]
	public class RepresentationType : NamedConstant<RepresentationType>
	{
		public static readonly RepresentationType AdLitem = new RepresentationType("adlitem", "AD LITEM", "AD LITEM", 3);
		public static readonly RepresentationType Defendant = new RepresentationType("defendant", "DEFENDANT", "DEFENDANTS", 5);
		public static readonly RepresentationType ActualIntervenor = new RepresentationType("actualIntervenor", "INTERVENOR", "INTERVENORS", 4);
		public static readonly RepresentationType PotentialIntervenor = new RepresentationType("potentialIntervenor", "INTERVENOR", "INTERVENORS", 4);
		public static readonly RepresentationType Plaintiff = new RepresentationType("plaintiff", "PLAINTIFF", "PLAINTIFFS", 1);
		public static readonly RepresentationType CoPlaintiff = new RepresentationType("coplaintiff", "CO-PLAINTIFF", "CO-PLAINTIFFS", 2);

		private RepresentationType(string key, string singularDescription, string pluralDescription, int sortOrder)
		{
			SingularDescription = singularDescription;
			PluralDescription = pluralDescription;
			SortOrder = sortOrder;
			Add(key, this);
		}

		public string PluralDescription { get; }
		public string SingularDescription { get; }
		public int SortOrder { get; }
	}
}
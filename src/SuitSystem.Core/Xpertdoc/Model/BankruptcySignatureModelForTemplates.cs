using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class BankruptcySignatureModelForTemplates
	{
		public string AttorneysFor { get; set; }
		public string Claimants { get; set; }
		public string SignDate { get; set; }
		public AttorneyModelForTemplates SigningAttorney { get; set; }
        public string CourtState { get; set; }
    }
}
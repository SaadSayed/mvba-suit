using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class SecretaryOfStateModelForTemplates
	{
		public string Description { get; set; }
		public bool IsCorporation { get; set; }
		public bool IsForeignCorporateFiduciary { get; set; }
		public bool IsIndividual { get; set; }
		public bool IsLLC { get; set; }
		public bool IsLP { get; set; }
		public bool IsOutOfState { get; set; }
		public bool RegisteredAgentInactiveOrRevoked { get; set; }
		public bool RegisteredAgentNotAppointed { get; set; }
		public bool RegisteredAgentNotFound { get; set; }
		public bool RegisteredAgentNotRequired { get; set; }
	}
}
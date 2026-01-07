using System;

using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class ParticipantModelForTemplates
	{
		public ContactDetails Address { get; set; }
		public string FormattedAddress { get; set; }
		public string Name { get; set; }
	}
}
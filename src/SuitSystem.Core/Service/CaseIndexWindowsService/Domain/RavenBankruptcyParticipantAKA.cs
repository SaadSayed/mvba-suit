using JetBrains.Annotations;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenBankruptcyParticipantAKA
	{
		public int AkaId { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Name { get; set; } = null;
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string NameType { get; set; } = null;
	}
}
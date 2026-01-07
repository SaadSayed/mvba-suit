using JetBrains.Annotations;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenBankruptcyDebtorDBA
	{
		public int DbaId { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Name { get; set; } = null;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string NameType { get; set; } = null;
	}
}
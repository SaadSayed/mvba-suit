using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class BankruptcyPacerNameCorrectionMap : DomainEntityMap<BankruptcyPacerNameCorrection>
	{
		public const int PacerNameMaxLength = 2000;
		public const int CorrectedNameMaxLength = 2000;

		public BankruptcyPacerNameCorrectionMap()
		{
			Map(x => x.PacerName).Length(PacerNameMaxLength);
			Map(x => x.CorrectedName).Length(CorrectedNameMaxLength);
		}
	}
}
using System;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Persistence
{
	public class SuitLastAction
	{
        public string CaseCauseNumberForChangeDetection { get; set; }
		public string CauseNumber { get; set; }
		public DateTime? JudgmentDate { get; set; }
		public int? JudgmentFromYear { get; set; }
		public int? JudgmentToYear { get; set; }
		public PropertyAccountHistory PropertyAccountHistory { get; set; }
		public string EnterprisePropertyAccountId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool SendLastAction { get; set; }
	}
}
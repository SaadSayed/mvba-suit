using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Constants
{
	public class WorkOrderReportType : NamedConstant<WorkOrderReportType>
	{
		public static readonly WorkOrderReportType MassMail = new WorkOrderReportType("massmail", "MASSMAIL");

		private WorkOrderReportType([NotNull] string key, [NotNull] string description)
		{
			Add(key, this);
			Description = description;
		}

		[NotNull]
		public string Description { get; }
	}
}
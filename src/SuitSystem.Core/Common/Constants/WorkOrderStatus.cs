using System;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Common.Constants
{
    [DomainEntityUIDescription("Work Order Status")]
    public class WorkOrderStatus : NamedConstant<WorkOrderStatus>
	{
		public static readonly WorkOrderStatus New = new WorkOrderStatus("new", "New", "New");
		public static readonly WorkOrderStatus ReadyForProcessing = new WorkOrderStatus("readyforprocessing", "Ready for Processing", "Ready");
		public static readonly WorkOrderStatus Processed = new WorkOrderStatus("processed", "Processed", "Processed");
		public static readonly WorkOrderStatus Failed = new WorkOrderStatus("failed", "Failed", "Failed");

		private WorkOrderStatus([NotNull] string key, [NotNull] string description, string shortDescription)
        {
            if (!key.Equals(description, StringComparison.CurrentCultureIgnoreCase))
            {
                // add any descriptions first b/c the key that gets used is the last thing added
                Add(description, this);
            }
            Add(key, this);

            Description = description;
            ShortDescription = shortDescription;
        }
		
		[NotNull]
		public string Description { get; }
        [NotNull]
		public string ShortDescription { get; }

        [CanBeNull]
		public static string GetKey([CanBeNull] string value)
		{
			return value is null ? null : new string(value.ToCharArray().Where(c => !char.IsWhiteSpace(c)).ToArray()).ToLower();
		}
	}
}
using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Constants
{
	public class ProcessRunStatus : NamedConstant<ProcessRunStatus>
	{
		public static readonly ProcessRunStatus Completed = new ProcessRunStatus("Completed", false, false, false, true);
		public static readonly ProcessRunStatus Deleted = new ProcessRunStatus("Deleted", false, false, false, false);
		public static readonly ProcessRunStatus Error = new ProcessRunStatus("Error", false, false, false, true);
		public static readonly ProcessRunStatus ErrorInImport = new ProcessRunStatus("Error in Import", true, false, true, false);
		public static readonly ProcessRunStatus Importing = new ProcessRunStatus("Importing from DJ...", false, false, true, false);
		public static readonly ProcessRunStatus Loaded = new ProcessRunStatus("Loaded", false, false, false, true);
		public static readonly ProcessRunStatus Loading = new ProcessRunStatus("Loading...", false, false, false, false);

		public static readonly ProcessRunStatus Purged = new ProcessRunStatus("Purged", false, false, false, false);
		public static readonly ProcessRunStatus Purging = new ProcessRunStatus("Purging...", false, false, false, false);

		public static readonly ProcessRunStatus QueuedForDelete = new ProcessRunStatus("Queued for Delete", false, false, false,
			false);
		public static readonly ProcessRunStatus QueuedForLoad = new ProcessRunStatus("Queued for Load", false, false, false, false);
		public static readonly ProcessRunStatus QueuedForPurge = new ProcessRunStatus("Queued for Purge", false, false, false,
			false);
		public static readonly ProcessRunStatus QueuedForVerify = new ProcessRunStatus("Queued for Verify", false, false, false,
			false);
		public static readonly ProcessRunStatus ReadyToLoad = new ProcessRunStatus("Ready to Load", true, false, true, false);
		public static readonly ProcessRunStatus Running = new ProcessRunStatus("Running...", false, false, false, true);
		public static readonly ProcessRunStatus Verified = new ProcessRunStatus("Verified", true, true, true, false);
		public static readonly ProcessRunStatus Verifying = new ProcessRunStatus("Verifying...", false, false, false, false);

		private ProcessRunStatus([NotNull] string description, bool canBeQueuedForVerify, bool canBeQueuedForLoad,
			bool canBeQueuedForDelete, bool canBeQueuedForPurge)
		{
			Add(description, this);
			Description = description;
			CanBeQueuedForLoad = canBeQueuedForLoad;
			CanBeQueuedForVerify = canBeQueuedForVerify;
			CanBeQueuedForDelete = canBeQueuedForDelete;
			CanBeQueuedForPurge = canBeQueuedForPurge;
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool CanBeQueuedForDelete { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool CanBeQueuedForLoad { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool CanBeQueuedForPurge { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool CanBeQueuedForVerify { get; }

		[NotNull]
		public string Description { get; }
	}
}
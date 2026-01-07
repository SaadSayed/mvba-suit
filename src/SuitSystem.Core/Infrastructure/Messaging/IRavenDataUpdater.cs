namespace SuitSystem.Core.Infrastructure.Messaging
{
	public interface IRavenDataUpdater
	{
		void Update();

		/// <summary>
		/// should be false unless the updater is expected to change from release to release
		/// </summary>
		bool CanBeReRun { get; }
	}
}
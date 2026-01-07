namespace SuitSystem.Core.Common.Dataload
{
	public class RollbackPair
	{
		public RollbackPair(string rollbackIndicator, string rollbackDate)
		{
			RollbackIndicator = rollbackIndicator;
			RollbackDate = rollbackDate;
		}

		public string RollbackIndicator { get; }
		/// <summary>
		/// yyyymmdd
		/// </summary>
		public string RollbackDate { get; }
	}
}
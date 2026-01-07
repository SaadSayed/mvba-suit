using MvbaCore;

namespace SuitSystem.Core.Service.LastActions
{
	public class ResultType : NamedConstant<ResultType>
	{
		public static readonly ResultType DelayProcessing = new ResultType("delayprocessing");
		[DefaultKey]
		public static readonly ResultType Processed = new ResultType("processed");
		public static readonly ResultType ProcessAgain = new ResultType("processagainimmediately");
		public static readonly ResultType Error = new ResultType("error");

		private ResultType(string key)
		{
			Add(key, this);
		}
	}
}
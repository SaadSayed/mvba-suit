using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Infrastructure
{
	public static class EnvironmentExtensions
	{
		public static bool IsUITestEnvironment()
		{
			return Common.EnvironmentExtensions.IsBuildServer() ||
				(Common.EnvironmentExtensions.IsProgrammerBox() || Common.EnvironmentExtensions.IsTestServer()) &&
				IoCUtility.GetInstance<IRepository>().ExecuteScalar(new CountDefendantAnswersScalarQuery()) == 0;
		}
	}
}
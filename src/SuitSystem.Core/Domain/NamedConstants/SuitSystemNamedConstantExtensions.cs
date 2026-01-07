using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public static class SuitSystemNamedConstantExtensions
	{
		public static string GetDescription<T>(this T value) where T : NamedConstant<T>
		{
			if (!(value is IHaveDescription namedConstantWithDescription))
			{
				return "";
			}
			return namedConstantWithDescription.Description;
		}
	}
}
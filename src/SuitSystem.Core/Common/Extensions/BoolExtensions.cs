// ReSharper disable once CheckNamespace
namespace System
{
	public static class BoolExtensions
	{
		public static string ToYN(this bool value)
		{
			return value ? "Y" : "N";
		}
	}
}
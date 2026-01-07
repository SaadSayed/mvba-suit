using SuitSystem.Core.Messaging;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Extensions
{
	public static class IHaveStringIdExtensions
	{
		public static string ToJson<T>(this T item)
			where T : IHaveStringId
		{
			return JsonReaderWriter.SerializeForWebRequest(item);
		}

		public static string GetControlNumber<T>(this T item)
			where T : IHaveStringId
		{
			return item.Id.GetControlNumberFromRavenId();
		}
	}
}
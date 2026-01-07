using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.Fakes
{
	public class FakeFogbugzNotifier : IFogbugzNotifier
	{
		public void Notify(string subject, string data)
		{
		}
	}
}
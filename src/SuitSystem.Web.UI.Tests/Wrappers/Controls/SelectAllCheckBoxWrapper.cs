using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Accessors;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class SelectAllCheckBoxWrapper
	{
		private readonly string _id;
		private readonly IBrowserContext _browserContext;
		private readonly string _listName;

		public SelectAllCheckBoxWrapper(string id, IBrowserContext browserContext)
		{
			_listName = id.Replace("selectAll_", "");
			_id = id;
			_browserContext = browserContext;
		}

		public void CheckIt()
		{
			_browserContext.CheckBoxWithId(_id).CheckIt();
			_browserContext.WaitUntil(x => x.CheckBoxesWithName(_listName).All(y => y.CheckedState().IsTrue));
		}

		public IReadOnlyBooleanState Exists()
		{
			return _browserContext.CheckBoxWithId(_id).Exists();
		}
	}
}
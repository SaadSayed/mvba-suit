using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.EFiling.Tests.Wrappers.Extensions
{
	public static class AttorneyEditWrapperExtensions
	{
		public static AttorneyEditPageWrapper SetEFileTexasAttorneyId(this AttorneyEditPageWrapper attorneyEditPageWrapper, string attorney)
		{
			var attorneySurname = attorney.Trim().Split(' ').Last(); // build has M Elizabeth Vaughn, prod has Mary Vaughn, so find match by surname
			var browser = ((IPageWrapper)attorneyEditPageWrapper).BrowserContext;
			var attorneyName = (string)browser.DropDownListWithLabel("eFiling Id:").Options.First(y=>y.Text.Contains(attorneySurname).IsTrue).Text;
			attorneyEditPageWrapper.UiState("select eFiling Attorney '" + attorneyName + "'",
				x => x.SetDropDownListWithLabelTo("eFiling Id:",attorneyName));
			attorneyEditPageWrapper.SelectedAttorneyName = attorneyName;
			return attorneyEditPageWrapper;
		}
		public static AttorneyEditPageWrapper SelectAnyEFileTexasAttorney(this AttorneyEditPageWrapper attorneyEditPageWrapper)
		{
			var browser = ((IPageWrapper)attorneyEditPageWrapper).BrowserContext;
			var attorneyName = (string)browser.DropDownListWithLabel("eFiling Id:").Options.First(y=>y.Text.Contains("Vaughn").IsTrue).Text;
			attorneyEditPageWrapper.UiState("select eFiling Attorney '" + attorneyName + "'",
				x => x.SetDropDownListWithLabelTo("eFiling Id:",attorneyName));
			attorneyEditPageWrapper.SelectedAttorneyName = attorneyName;
			return attorneyEditPageWrapper;
		}
	}
}
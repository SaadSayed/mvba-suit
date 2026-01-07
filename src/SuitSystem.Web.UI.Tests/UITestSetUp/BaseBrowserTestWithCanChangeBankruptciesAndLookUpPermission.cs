namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithCanChangeBankruptciesAndLookUpPermission : BrowserTestBase
	{
		protected override void BeforeFirstTest()
		{
// ReSharper disable once RedundantArgumentDefaultValue
			WithPermissionToChangeBankruptcies();
// ReSharper disable once RedundantArgumentDefaultValue
			WithPermissionToChangeLookupData();
			base.BeforeFirstTest();
		}
	}
}
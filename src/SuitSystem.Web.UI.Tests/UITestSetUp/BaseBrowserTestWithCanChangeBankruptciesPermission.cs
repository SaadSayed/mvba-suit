namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithCanChangeBankruptciesPermission : BrowserTestBase
	{
		protected override void BeforeFirstTest()
		{
// ReSharper disable once RedundantArgumentDefaultValue
			WithPermissionToChangeBankruptcies(true);
            WithPermissionToChangeLookupData(true); // because we generally have to set the default bankruptcy attorney

            base.BeforeFirstTest();
		}
	}
}
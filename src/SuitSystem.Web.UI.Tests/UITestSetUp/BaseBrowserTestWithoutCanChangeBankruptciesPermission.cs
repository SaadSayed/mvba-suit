namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithoutCanChangeBankruptciesPermission : BrowserTestBase
	{
		protected override void BeforeFirstTest()
		{
// ReSharper disable once RedundantArgumentDefaultValue
			WithPermissionToChangeBankruptcies(false);

			base.BeforeFirstTest();
		}
	}
}
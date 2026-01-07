namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithAdminPermission : BrowserTestBase
	{
		protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();

            // ReSharper disable once RedundantArgumentDefaultValue
            WithIsAdminPermission(true);
		}
	}
}
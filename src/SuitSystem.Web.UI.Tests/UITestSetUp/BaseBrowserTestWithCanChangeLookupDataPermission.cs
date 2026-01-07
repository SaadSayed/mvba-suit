namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithCanChangeLookupDataPermission : BrowserTestBase
	{
		/// <inheritdoc />
		protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();

            WithPermissionToChangeLookupData();

		}
	}
}
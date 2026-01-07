namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithCanDeleteFilePermission : BrowserTestBase
	{
		protected override void BeforeFirstTest()
		{
// ReSharper disable once RedundantArgumentDefaultValue
			WithPermissionToDeleteFiles();

			base.BeforeFirstTest();
		}
	}
}
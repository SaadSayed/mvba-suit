namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithoutCanDeleteFilePermission : BrowserTestBase
	{
		protected override void BeforeFirstTest()
		{
// ReSharper disable once RedundantArgumentDefaultValue
			WithPermissionToDeleteFiles(false);

			base.BeforeFirstTest();
		}
	}
}
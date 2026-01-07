namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithIsAdminAndCanChangeLookupDataPermission : BrowserTestBase
	{
		/// <inheritdoc />
		protected override void BeforeFirstTest()
		{
// ReSharper disable once RedundantArgumentDefaultValue
			WithIsAdminPermission(true);
			WithPermissionToChangeLookupData();

			base.BeforeFirstTest();
		}
	}
}
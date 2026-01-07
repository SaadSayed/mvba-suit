namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithoutCanChangeLookupDataPermission : BrowserTestBase
	{
		/// <inheritdoc />
		protected override void BeforeFirstTest()
		{
// ReSharper disable once RedundantArgumentDefaultValue
			WithPermissionToChangeLookupData(false);

			base.BeforeFirstTest();
		}
	}
}
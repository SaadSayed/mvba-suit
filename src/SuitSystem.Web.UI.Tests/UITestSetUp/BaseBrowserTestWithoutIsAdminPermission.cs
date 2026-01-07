namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithoutIsAdminPermission : BrowserTestBase
	{
		/// <inheritdoc />
		protected override void BeforeFirstTest()
		{
// ReSharper disable once RedundantArgumentDefaultValue
			WithIsAdminPermission(false);

			base.BeforeFirstTest();
		}
	}
}
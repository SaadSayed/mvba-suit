namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithIsAdminPermission : BrowserTestBase
	{
		/// <inheritdoc />
		protected override void BeforeFirstTest()
		{
// ReSharper disable once RedundantArgumentDefaultValue
			WithIsAdminPermission(true);

			base.BeforeFirstTest();
		}
	}
}
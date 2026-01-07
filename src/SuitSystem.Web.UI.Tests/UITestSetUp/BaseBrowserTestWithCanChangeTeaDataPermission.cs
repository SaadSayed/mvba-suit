namespace SuitSystem.Web.UI.Tests.UITestSetUp
{
	public class BaseBrowserTestWithCanChangeTeaDataPermission : BrowserTestBase
	{
		/// <inheritdoc />
		protected override void BeforeFirstTest()
		{
// ReSharper disable once RedundantArgumentDefaultValue
			WithPermissionToChangeTeaData(true);

			base.BeforeFirstTest();
		}
	}
}
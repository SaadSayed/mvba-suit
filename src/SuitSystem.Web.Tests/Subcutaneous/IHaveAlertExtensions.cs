using SuitSystem.Core;

namespace SuitSystem.Web.Tests.Subcutaneous
{
    public static class IHaveAlertExtensions
    {
        public static void VerifySuccess(this IHaveAlert item, string expectedMessage=null, bool expectSuccess=true, int expectedStatusCode = 200)
        {
            item.Alert.VerifySuccess(expectedMessage, expectSuccess, expectSuccess ? expectedStatusCode : expectedStatusCode == 200 ? 422 : expectedStatusCode);
        }
    }
}
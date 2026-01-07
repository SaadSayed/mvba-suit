using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core;

namespace SuitSystem.Web.Tests.Subcutaneous
{
    public static class AlertExtensions
    {
        public static void VerifySuccess(this Alert item, string expectedMessage=null, bool expectSuccess=true, int expectedStatusCode = 200)
        {
            if (item is null)
            {
                return;
            }
            if (!(expectedMessage is null))
            {
                if (expectedMessage.StartsWith("*") && expectedMessage.EndsWith("*"))
                {
                    var substring = expectedMessage.Substring(1, expectedMessage.Length - 2);
                    if (!item.Text.Contains(substring))
                    {
                        Assert.Fail("(" + item.Text + ") should contain:" + substring);
                    }
                }
                else if (expectedMessage.StartsWith("*"))
                {
                    var substring = expectedMessage.Substring(1);
                    if (!item.Text.EndsWith(substring))
                    {
                        Assert.Fail("(" + item.Text + ") should end with:" + substring);
                    }
                }
                else if (expectedMessage.EndsWith("*"))
                {
                    var substring = expectedMessage.Substring(0, expectedMessage.Length - 1);
                    if (!item.Text.StartsWith(substring))
                    {
                        Assert.Fail("(" + item.Text + ") should start with:" + substring);
                    }
                }
                else
                {
                    item.Text.ShouldBeEqualTo(expectedMessage, "Expected '" + expectedMessage + "' but was '" + item.Text + "'");
                }
            }
            if (!expectSuccess)
            {
                item.IsError().ShouldBeTrue("Expected error but was " + item.Type + " -- " + item.Text);
            }
            else
            {
                // error false allows warning to be treated as success too
                item.IsError().ShouldBeFalse("Expected success but was " + item.Type + " -- " + item.Text);
            }

            if (item.StatusCode != expectedStatusCode)
            {
                item.StatusCode.ShouldBeEqualTo(expectedStatusCode, "Expected status code " + expectedStatusCode + " but was " + item.StatusCode+" due to "+ item.Text);
            }
        }
    }
}
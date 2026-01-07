using System.Linq;
using System.Reflection;
using System.Text;

using NUnit.Framework;

using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Tests
{
    [TestFixture]
    public class All_controller_actions_marked_with_an_IAmPermissionAttribute
    {
        [Test][Retry(2)]
        public void Should_not_have_more_than_one_permission_attribute()
        {
            var errors = new StringBuilder();

            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                foreach (var action in controller.GetMethods())
                {
                    var permissionAttributes = action.GetCustomAttributes().Where(x => x is IAmPermissionAttribute).ToList();
                    if (permissionAttributes.Count <= 1)
                    {
                        continue;
                    }
                    errors.Append(controller.Name + "/" + action.Name + " - has multiple permission attributes");
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }
    }
}
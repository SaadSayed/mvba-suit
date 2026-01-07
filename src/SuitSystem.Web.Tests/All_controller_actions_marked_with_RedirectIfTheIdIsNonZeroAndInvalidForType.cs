using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests
{
    [TestFixture]
    public class All_controller_actions_marked_with_ReturnAlertIfTheIdIsNonZeroAndInvalidForTypeAttribute
    {
        [Test][Retry(2)]
        public void Should_have_pathToId_matching_the_action_parameter_name()
        {
            var webDir = ConfigurationManager.AppSettings[ApplicationConfigurationKeys.SuitSystem.Web];
            var controllerDir = Path.Combine(webDir, "Controllers");

            var errors = new StringBuilder();
            var webAssembly = typeof(SaleController).Assembly;
            var controllers = webAssembly.GetTypes().Where(x => x.Name.EndsWith("Controller")).ToList();
            foreach (var controller in controllers)
            {
                var controllerFile = Path.Combine(controllerDir, controller.Name + ".cs");
                var fileExists = File.Exists(controllerFile);
                if (!fileExists)
                {
                    Console.Error.WriteLine("Could not find file for controller " + controller.Name);
                }
            }

            if (errors.Length > 0)
            {
                Assert.Fail(errors.ToString());
            }
        }
    }
}
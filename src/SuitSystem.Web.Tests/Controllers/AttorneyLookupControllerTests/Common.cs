using System;

namespace SuitSystem.Web.Tests.Controllers.AttorneyLookupControllerTests
{
    public static class Common
    {
        public static string GetRandomName()
        {
            return Guid.NewGuid().ToString();
        }
    }
}

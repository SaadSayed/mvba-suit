using System;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Web.Tests.Controllers.BatchControllerTests
{
    public static class Common
    {
        public static void SetRequiredFields(CreateBatchAngular.Request model)
        {
            model.Name = Guid.NewGuid().ToString().Substring(0, RavenBatch.MaxNameLength);
        }
    }
}
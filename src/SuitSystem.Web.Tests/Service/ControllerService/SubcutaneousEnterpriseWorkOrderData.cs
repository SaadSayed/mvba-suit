using System.IO;
using System.Linq;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Tests.Core.Common;
using SuitSystem.Tests.Core.Service.EnterpriseData;

namespace SuitSystem.Web.Tests.Service.ControllerService
{
	public static class SubcutaneousEnterpriseWorkOrderData
	{
		private static RavenWorkOrder Load(string workOrderFile, string jurisdictionName)
		{
			var filePath = PathUtility.FindFileInDirectory(workOrderFile, "TestData");
			WorkOrder workOrder;
			using (var stream = File.OpenRead(filePath))
			{
				workOrder = JsonReaderWriter.DeserializeFromJsonStream<WorkOrder>(stream);
			}

			var ravenWorkOrder = EnterpriseToImpactWorkOrdersMessageHandlerTests.ConvertToRavenWorkOrder(workOrder, jurisdictionName);
			var jurisdiction =Subcutaneous.TestObjects.GetOrCreateJurisdiction(ravenWorkOrder.JurisdictionCode, ravenWorkOrder.JurisdictionName);
            if (!(ravenWorkOrder.Events is null))
            {
                foreach (var subjurisdictionCode in ravenWorkOrder.Events.SelectMany(x => x.EventTotals).Select(x => x.SubjurisdictionCode).Distinct())
                {
                    Subcutaneous.TestObjects.GetNewSubjurisdiction(subjurisdictionCode, jurisdiction);
                }
            }

            var ravenDbSaveService = IoCUtility.GetInstance<IRavenDbSaveService>();
			ravenDbSaveService.Save(ravenWorkOrder);

			return ravenWorkOrder;
		}

		public static RavenWorkOrder LoadAndersonWorkOrder()
		{
			// file has 1 work order
			return Load("AndersonWorkOrder.json", "Anderson County");
		}
		public static RavenWorkOrder LoadBurnetCADWorkOrder()
		{
			// file has multiple work orders
			return Load("BurnetCADWorkOrder.json", "Burnet Central Appr Dist");
		}

		// ReSharper disable once SuggestBaseTypeForParameter
	}
}
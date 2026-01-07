using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Tests.Core.Common;
using SuitSystem.Tests.Core.Service.EnterpriseData;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts.MassMail
{
	public static class EnterpriseWorkOrderData
	{
		public static RavenWorkOrder LoadAndersonWorkOrder()
		{
			// file has 1 work order
			var workOrder = JsonReaderWriter.DeserializeFromJsonFile<WorkOrder>(PathUtility.FindFileInDirectory("AndersonWorkOrder.json", "TestData"));
			return Load(workOrder,
				x => x.HalfPay = IncludeExcludeOnly.Exclude.Description,
				x => x.HalfPayType = AccountsOrTaxRecords.Accounts.Key,
				x => x.QuarterPay = IncludeExcludeOnly.Exclude.Description,
				x => x.QuarterPayType = AccountsOrTaxRecords.Accounts.Key,
				x => x.TaxRecordFilterType = TaxYearFilterType.BetweenYearsInclusive.Key,
				x => x.FilterTaxRecordsStartYear = 2015,
				x => x.FilterTaxRecordsEndYear = 2017,
				x => x.SpecificYearSelection = true,
				x => x.CurrentYearRequirement = MustMustNotMay.May.Key,
				x => x.PriorYearRequirement = MustMustNotMay.Must.Key,
				x => x.PropertyAccountTypes = new List<string>
				{
					PropertyAccountType.Real.Key,
					PropertyAccountType.Oil.Key
				},
				x => x.IncludeBankruptcyAccounts = true,
				x => x.IncludeNonDelinquentTaxRecords = false,
				x => x.HoldKeys = new List<string>
				{
					"Hardship",
					"PayoutAgreement"
				},
				x => x.ActiveSuits = IncludeExcludeOnly.Include.GetDescription(),
				x => x.Judgments = IncludeExcludeOnly.Include.GetDescription(),
				x => x.SelectedSubjurisdictionKeys = new List<string>{"L001_000"}
			);
		}

		public static RavenWorkOrder LoadBurnetCADWorkOrder()
		{
			// file has multiple work orders
			var workOrders = JsonReaderWriter.DeserializeFromJsonFile<List<WorkOrder>>(PathUtility.FindFileInDirectory("BurnetCADWorkOrder.json", "TestData"));
			RavenWorkOrder last = null;
			foreach (var workOrder in workOrders)
			{
				last = Load(workOrder);
			}
			return last;
		}

		private static RavenWorkOrder Load(WorkOrder workOrder, params Action<RavenWorkOrder>[] updates)
		{
			var repository = IoCUtility.GetInstance<IRepository>();
			var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(workOrder.JurisdictionCode);

			var ravenWorkOrder = EnterpriseToImpactWorkOrdersMessageHandlerTests.ConvertToRavenWorkOrder(workOrder, jurisdiction.ContractSortName);
			foreach (var update in updates)
			{
				update(ravenWorkOrder);
			}

            JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(jurisdiction, 9);

			if (jurisdiction.Inactive)
			{
				jurisdiction.Inactive = false;
				repository.Save(jurisdiction);
				BrowserTestBase.TryForceNHibernateReload();
			}

			var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
			using (var session = ravenDbRepository.OpenSessionForUpdate)
			{
				session.Store(ravenWorkOrder);
				session.SaveChanges("set up data for work order");
			}

			WaitUntil.WorkOrderIsEditable(ravenWorkOrder.Number);

			var dropDownListValueService = IoCUtility.GetInstance<IDropDownListValueService>();
			var ravenWorkOrders = dropDownListValueService.GetWorkOrders().ToList();
			while (ravenWorkOrders.All(x => x.Id != ravenWorkOrder.Id))
			{
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(50));
				ravenWorkOrders = dropDownListValueService.GetWorkOrders().ToList();
			}

			return ravenWorkOrder;
		}
	}
}
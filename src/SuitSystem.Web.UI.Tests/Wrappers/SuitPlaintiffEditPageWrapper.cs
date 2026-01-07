using System;
using System.Collections.Generic;
using System.IO;

using FluentBrowserAutomation;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitPlaintiffEditPageWrapper : SuitCaseRelatedPageBase
	{
		public SuitPlaintiffEditPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
		}

		public SuitPlaintiffNewPageWrapper AddNew()
		{
			this.UiState(x => x.NavigationControlWithText("New").ClickAndWaitForAngular());
			return new SuitPlaintiffNewPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitPlaintiffEditPageWrapper Save()
		{
			this.UiState(
				x => x.ButtonWithText("Save").ClickAndWaitForAngular(),
				x => x.get_success_message_angular("Plaintiff was successfully saved"));
			return this;
		}

		public SuitPlaintiffEditPageWrapper Update()
		{
			this.UiState(
				x => x.ButtonWithText("Save").ClickAndWaitForAngular(),
				x => x.get_success_message_angular("Plaintiff was successfully updated."));
			return this;
		}


		public AttorneyLookupModalWrapper SearchImpact()
		{
			this.UiState(
				x => x.NavigationControlWithId("lnk_attorneyNameSearch").ClickAndWaitForAngular(),
				x => x.DivWithId("divSearchAttorney-dialog-form").ShouldBeVisible(),
				x => x.WaitUntil(y => y.RadioOptionWithId("searchResultId_0").Exists().IsTrue, errorMessage:"wait for search results"));
			return new AttorneyLookupModalWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitPlaintiffEditPageWrapper ClearServiceContact()
		{
			this.UiState(x => x.NavigationControlWithId("lnk_clearServiceContactName").ClickAndWaitForAngular());
			return this;
		}

		public static void CreateCachedAttorneyServiceResult(IServiceContact serviceContact)
		{
			var cacheInfo = new List<IServiceContact> { serviceContact };
			var cacheFileName = LookupEFileTexasServiceContacts.GetServiceContactCacheFileName(serviceContact.FirstName, serviceContact.LastName, serviceContact.Email, serviceContact.FirmName);
			var filePath = IoCUtility.GetInstance<IEFileTexasCachedInfoCommon>().CacheService.CreateCachedFilePath(cacheFileName);
			JsonReaderWriter.SerializeToFile(cacheInfo, filePath);
			File.Delete(filePath+"_error");
		}

		public AttorneyLookupModalWrapper SearchServiceContacts(params Action<IBrowserContext>[] actions)
		{
			this.UiState(
				x => x.NavigationControlWithId("btnServiceContactNameSearch").ClickAndWaitForAngular(),
				x => x.WaitUntil(y=>y.InputWithId("serviceContactSearchFirmName").IsVisible().IsTrue)
			);

			if (actions.Length > 0)
			{
				this.UiState(actions);
			}

			this.UiState(
				x => x.NavigationControlWithText("Search").ClickAndWaitForAngular()
			);
			
			this.UiState(
				x => x.WaitUntil(y => y.RadioOptionWithId("serviceContactSearchResultId_0").Exists().IsTrue, 60, "wait for eFileTexas contact search result to exist"));
			return new AttorneyLookupModalWrapper(SuitCaseDetailPageWrapper, this);
		}
	}
}
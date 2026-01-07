using System.Linq;

using FluentBrowserAutomation;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CountyListPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public CountyListPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public CountyEditPageWrapper EditCountyWithId(int id)
        {
            this.UiState(x => x.ListWithId("lstCounties").RowWithId(BrowserTestBase.GetListItemId(id)).ClickAndWaitForAngular());
            return new CountyEditPageWrapper(this);
        }

        public CountyEditPageWrapper EditCountyWithName(string countyName)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            if (!BrowserTestBase.IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage && mediator.GetEFilingApi() == EFilingApi.EFileTexas)
            {
                var counties = mediator.GetAllCounties().Where(x => x.Name == countyName).ToList();
                foreach (var county in counties)
                {
                    mediator.Send(new EnsureCodesAreCachedForCourt.Request(county.EFileTexasCourt.Code, county)).Wait();
                }
            }

            this.UiState(x => x.TextBoxWithId("searchCountyNames").SetTo(countyName));
            this.UiState(x => x.LinkWithId("county_" + countyName.Replace(" ", "")).ClickAndWaitForAngular());
            this.UiState(x => x.WaitUntil(y => y.NavigationControlWithId("btnShowEfiling").Exists().IsTrue));
            this.UiState(x => x.NavigationControlWithId("btnShowEfiling").Click());
            this.UiState(x => x.WaitForSpinnerToHide());
            this.UiState(x => x.WaitUntil(y => y.NavigationControlWithId("caseConfiguration_edit").Exists().IsTrue, 60));
            this.UiState(x => x.WaitUntil(y => y.NavigationControlWithId("caseConfiguration_edit").IsVisible().IsTrue));
            return new CountyEditPageWrapper(this);
        }

        public HomePageWrapper ReturnToHomePage()
        {
            this.UiState(x => x.LinksWithClassName("navbar-brand").First().ClickAndWaitForAngular());
            return new HomePageWrapper(_browserContext);
        }
    }
}
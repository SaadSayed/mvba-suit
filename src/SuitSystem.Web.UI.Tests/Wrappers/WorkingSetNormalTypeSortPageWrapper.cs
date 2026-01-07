using System;
using System.Linq;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using OpenQA.Selenium;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class WorkingSetNormalTypeSortPageWrapper : IPageWrapper
    {
        public WorkingSetNormalTypeSortPageWrapper(IPageWrapper pageWrapper)
        {
            BrowserContext = pageWrapper.BrowserContext;
        }

        public IBrowserContext BrowserContext { get; }

        public WorkingSetNormalTypeSortPageWrapper MoveLastItemToTheTop()
        {
            this.UiState(x =>
            {
                const string listId = "lstCases";
                x.WaitUntil(y => y.ListWithId(listId).Rows().Any());
                var listItems = x.ListWithId(listId).Rows().ToList();
                var itemIdsInOrder = listItems.Select(y => y.Element.GetAttribute("data-id")).ToArray();
                var last = listItems.Last().Element;
                last.FindElement(By.ClassName("move-top")).ClickAndWaitForAngular(x);
                new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000));
                x.WaitForSpinnerToHide();
                var firstItemAfter = "";
                x.WaitUntil(y =>
                {
                    var itemsAfter = x.ListWithId(listId).Rows().ToList();
                    firstItemAfter = itemsAfter.First().Element.GetAttribute("data-id");
                    return firstItemAfter != itemIdsInOrder.First();
                }, errorMessage: "wait for working set cases to change");
                x.RefreshPage();
                x.WaitForSpinnerToHide();
                x.WaitUntil(y => y.ListWithId(listId).Rows().Any());
                var itemsAfterRefresh = x.ListWithId(listId).Rows().ToList();
                var firstItemAfterRefresh = itemsAfterRefresh.First().Element.GetAttribute("data-id");
                firstItemAfterRefresh.ShouldBeEqualTo(firstItemAfter);
            });
            return this;
        }

        public class Controls
        {
            public static DivWrapper SelectSortEntitiesDiv(IBrowserContext x)
            {
                return x.DivWithId("selectSortEntities");
            }
            public static AngularNavigationControlWrapper Sort(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Sort"));
            }
        }
    }
}
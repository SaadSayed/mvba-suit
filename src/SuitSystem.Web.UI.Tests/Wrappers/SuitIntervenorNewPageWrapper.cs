using System;
using System.Collections.Generic;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class SuitIntervenorNewPageWrapper : SuitCaseRelatedPageBase
    {
        public SuitIntervenorNewPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
            : base(suitCaseDetailPageWrapper, pageWrapper)
        {
        }

        public SuitIntervenorNewPageWrapper AsMvbaClient(string value = null)
        {
            select_Mvba_client(value);
            return this;
        }

        public SuitIntervenorNewPageWrapper AsNonMvbaClient(string clientName = null)
        {
            select_non_Mvba_client();
            if (clientName.IsNullOrEmpty(true))
            {
	            set_the_Intervenor_name_to_Bob();
            }
            else
            {
	            set_the_Intervenor_name(clientName);
            }
            return this;
        }

        public SuitIntervenorEditPageWrapper Save()
        {
            this.UiState(x => x.NavigationControlWithText("Save").ClickAndWaitForAngular(),
                x => x.get_success_message_angular("Intervenor was successfully saved"),
                x => x.is_on_Edit_Intervenor_page());
            return new SuitIntervenorEditPageWrapper(SuitCaseDetailPageWrapper, this);
        }

        private void select_Mvba_client(string value = null)
        {
            this.UiState(x =>
            {
                if (!string.IsNullOrEmpty(value))
                {
                    x.DropDownListWithLabel("Client: ").Select(value);
                }
                else
                {
                    var unwantedValues = new List<string>
                    {
                        ClientType.NonMvbaClient.Description
                    }.ToArray();
					x.InputWithLabel("Client: ").SelectAnyOptionExcept(unwantedValues);
                }
            });
        }

        private void select_non_Mvba_client()
        {
            this.UiState(x => x.InputWithLabel("Client: ").SetTo(ClientType.NonMvbaClient.Description));
        }

        private void set_the_Intervenor_name_to_Bob()
        {
	        set_the_Intervenor_name("Bob I " + DateTime.Today.DayOfWeek);
        }

        private void set_the_Intervenor_name(string name)
        {
            this.UiState(x => x.InputWithLabel("Name: ").SetTo(name));
        }
    }
}
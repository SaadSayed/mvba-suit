using System;

using FluentBrowserAutomation;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class ClickSaveWrapper
	{
		private readonly IBrowserContext _browserContext;

		public ClickSaveWrapper(IBrowserContext browserContext)
		{
			_browserContext = browserContext;
		}

		public void SaveByLabelGetErrorMessageAngular(string errorMessage)
		{
			_browserContext.WaitUntil(x => x.NavigationControlWithText("Save").IsVisible().IsTrue);
			_browserContext.WaitUntil(x =>
			{
				try
				{
					x.NavigationControlWithText("Save").ClickAndWaitForAngular();
					x.get_error_message_angular(errorMessage);
					return true;
				}
				catch (Exception)
				{
					return false;
				}
			});
		}

        public void SaveByLabelGetSuccessMessageAngular(string successMessage)
		{
			_browserContext.WaitUntil(x => x.NavigationControlWithText("Save").IsVisible().IsTrue);
			_browserContext.WaitUntil(x =>
			{
				try
				{
					x.NavigationControlWithText("Save").ClickAndWaitForAngular();
					x.get_success_message_angular(successMessage);
					return true;
				}
				catch (Exception)
				{
					return false;
				}
			});
		}

		public void SaveByLabelGetSuccessMessageReact(string successMessage)
		{
			_browserContext.WaitUntil(x => x.NavigationControlWithText("Save").IsVisible().IsTrue);
			_browserContext.WaitUntil(x =>
			{
				try
				{
					Controls.Save(x).Click();
					x.get_success_message_react(successMessage);
					return true;
				}
				catch (Exception)
				{
					return false;
				}
			});
		}

		public void SaveByLabelGetSuccessMessageAngular<T>() where T : DomainEntity<T>, new()
		{
			_browserContext.WaitUntil(x => x.NavigationControlWithText("Save").IsVisible().IsTrue);
			_browserContext.WaitUntil(x =>
			{
				try
				{
					x.NavigationControlWithText("Save").ClickAndWaitForAngular();
					return true;
				}
				catch (Exception)
				{
					return false;
				}
			});
			_browserContext.WaitForSpinnerToHide(60);
			_browserContext.get_save_success_message_angular<T>();
		}
		public void SaveByLabelGetSuccessMessageReact<T>() where T : DomainEntity<T>, new()
        {
			_browserContext.WaitUntil(x => Controls.Save(x).IsVisible().IsTrue);
            Controls.Save(_browserContext).Click();
			// _browserContext.WaitUntil(x =>
			// {
			// 	try
			// 	{
   //                  Controls.Save(x).Click();
			// 		return true;
			// 	}
			// 	catch (Exception)
			// 	{
			// 		return false;
			// 	}
			// });
			_browserContext.get_save_success_message_react<T>();
		}
		
		public void SaveByLabelGetSuccessMessage2Angular<T>(string editPageDescription = null) where T : DomainEntity<T>, new()
		{
			_browserContext.WaitUntil(x => x.NavigationControlWithId("btnSave").IsVisible().IsTrue);
			_browserContext.WaitUntil(x =>
			{
				try
				{
					x.NavigationControlWithId("btnSave").ClickAndWaitForAngular();
					x.get_save_success_message_angular<T>();
					if (editPageDescription is null)
					{
						if (typeof(T) == typeof(Case))
							x.is_on_Detail_page<Case>();
						else if (typeof(T) == typeof(BankruptcyCase))
							x.is_on_Detail_page<BankruptcyCase>();
						else if (typeof(T) == typeof(BankruptcyPropertyAccount))
							x.is_on_Edit_Tract_Property_Account_page<BankruptcyPropertyAccount>();
						else if (typeof(T) == typeof(TractPropertyAccount))
							x.is_on_Edit_Tract_Property_Account_page();
						else
							x.is_on_Edit_page<T>();
					}
					else
						x.is_on_page("Edit", editPageDescription);
					return true;
				}
				catch (Exception)
				{
					return false;
				}
			});
		}


        public class Controls
        {
            public static ReactNavigationControlWrapper Save(IBrowserContext x)
            {
                return new ReactNavigationControlWrapper(x.NavigationControlWithId("Save"), NavigationControlIconType.Save);
            }
        }
	}
}
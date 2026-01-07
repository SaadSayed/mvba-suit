using System;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class JurisdictionEditPageWrapper : IPageWrapper
	{
		public JurisdictionEditPageWrapper(IPageWrapper pageWrapper)
		{
			BrowserContext = pageWrapper.BrowserContext;
		}

		public IBrowserContext BrowserContext { get; }

		public JurisdictionEditPageWrapper Save(string errorMessage = null)
		{
			this.UiState(x => x.ButtonWithText("Save").ClickAndWaitForAngular());
			if (errorMessage is null)
			{
				this.UiState(
					x => x.WaitForSpinnerToHide(),
					x => x.get_success_message_angular("Jurisdiction has been saved")
				);
			}
			else
			{
				this.UiState(x => x.get_angular_error_message(errorMessage));
			}
			return new JurisdictionEditPageWrapper(this);
		}

		
		public SubjurisdictionEditPageWrapper SelectSubjurisdiction(string subjurisdictionName)
		{
			this.UiState(
				x => x.LinkWithText(subjurisdictionName).ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide()
			);
			return new SubjurisdictionEditPageWrapper(this);
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper JurisdictionMappingCodes(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Jurisdiction Mapping Codes"));
            }
            public static AngularNavigationControlWrapper EditContractData(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("edit_contractData"));
            }
            public static CheckBoxWrapper IsLitigation(IBrowserContext x)
            {
                return x.CheckBoxWithId("isLitigationJurisdiction");
            }
            public static TextBoxWrapper LitigationContractDate(IBrowserContext x)
            {
                return x.TextBoxWithId("litigationContractDate");
            }
            public static TextBoxWrapper LitigationClientName(IBrowserContext x)
            {
                return x.TextBoxWithId("litigationClientName");
            }
            public static TextBoxWrapper LitigationOfficerName(IBrowserContext x)
            {
                return x.TextBoxWithId("litigationOfficerName");
            }
        }

        public static void EnsureJurisdictionHasDataload(Jurisdiction jurisdiction, int fileDateDayOfMonth)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            Dataload dataload = null;
            string jurisdictionDataLoadKey;
            if (!jurisdiction.HasDataloadKey)
            {
                jurisdictionDataLoadKey = null;
            }
            else
            {
                jurisdictionDataLoadKey = jurisdiction.DataLoadKey;
                dataload = mediator.TryGetDataload(jurisdictionDataLoadKey);
            }

            if (dataload is null)
            {
                // too late to fix the name in the ddl, but we *can* fix the root problem
                dataload = new Dataload
                {
                    Key = jurisdictionDataLoadKey ?? jurisdiction.Key + Guid.NewGuid(),
                    FileDate = new DateTime(2019, 2, fileDateDayOfMonth), // fileDateDayOfMonth make it possible to identify which test failed in logs
                    FileName = jurisdiction.Key + "Test"
                };
                var result = mediator.SaveToRavenDb(dataload);
                result.IsSuccess().ShouldBeTrue();
                if (jurisdictionDataLoadKey is null)
                {
                    jurisdiction.DataLoadKey = dataload.Key;
                    var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
                    var repository = IoCUtility.With(unitOfWork).GetInstance<IRepository>();
                    repository.Save(jurisdiction);
                    unitOfWork.Commit();
                }
            }
        }

    }
}
using System;
using System.Linq;

using FluentBrowserAutomation;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.CoPlaintiff
{
	[TestFixture]
	public class CoPlaintiffEditPageTests : BaseBrowserTestWithCanChangeLookupDataPermission
	{
		[Test][Retry(2)]
		public void Should_be_able_to_delete_a_CoPlaintiff()
		{
			var commonCoPlaintiff = CreateCommonCoPlaintiff();

			Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewCoPlaintiff()
                .UiState(x => x.WaitUntil(y=>
                {
                    var dropDownLists = x.DropDownLists().Select(z => z.Id).ToList();
                    return dropDownLists.Contains("client");
                }))
				.UiState(x =>
                    {
                        var dropDownList = x.DropDownLists().First(z => z.Id == "client");
                        dropDownList.Select(commonCoPlaintiff);
                    }
				)
				.Save()
				.UiState(
					x => x.ButtonWithText("Delete").ClickAndWaitForAngular(),
					x => x.WaitUntil(y => y.DivWithId("deleteModal_btnDelete").IsVisible().IsTrue),
					x => x.DivWithId("deleteModal_btnDelete").Element.FindElement(By.Id("deleteModal_btnDelete_btnConfirm")).ClickAndWaitForAngular(x),
					x => x.get_success_message_angular("Co-Plaintiff was successfully deleted")
				)
				;
		}

		public static string CreateCommonCoPlaintiff()
		{
			var name = Guid.NewGuid().ToString();
			var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
			var repository = IoCUtility.With(unitOfWork).GetInstance<IRepository>();
			var county = repository.GetAll<County>().First(x => x.Name == "Anderson");
			var coPlaintiffType = repository.GetAll<CoPlaintiffType>().First();
			var coPlaintiff = new CommonCoPlaintiff
			{
				Name = name,
				ContactPersonName = "Person",
				ContactPersonTitle = "Title",
				CoPlaintiffType = coPlaintiffType,
				Address = new Address
				{
					Street = "700 Jeffrey Way",
					City = "Round Rock",
					State = State.Texas,
					ZipCode = "78665"
				},
				IncludeInJudgment = true,
				IncludeInPetition = true,
				PetitionLanguage = "Petition Language2",
				JudgmentLanguage = "Judgment Language",
				ScheduleDisplayType = ScheduleDisplayType.ShowInTotal
			};
			coPlaintiff.Counties.Add(county);

            repository.Save(coPlaintiff);
			unitOfWork.Commit();

			return name;
		}
	}
}
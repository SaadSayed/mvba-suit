using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[UsedImplicitly]
	public class MyWorkingSetTests
	{
		[TestFixture]
		public class OrderWorkingSets : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_order_working_sets()
			{
				var workingSetModels = new List<WorkingSetListItemModel>();
				Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(workingSetModels.Add)
					.NewNormalWorkingSet()
					.GetModel(workingSetModels.Add)
					.NormalizeDisplayOrderNumbers(workingSetModels.OrderByDescending(x => x.Id).Select(x => x.Id));

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().OrderBy(x => x.DisplayOrderNumber).ToList();
				workingSets.Count.ShouldBeEqualTo(2);
				workingSets.First().Id.ShouldBeEqualTo(workingSetModels.Last().Id);
				workingSets.Last().Id.ShouldBeEqualTo(workingSetModels.First().Id);
			}
		}

		[TestFixture]
		public class RemoveSaleFromMyWorkingSet : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_a_list_of_working_sets__should_be_able_to_remove_selected_ones_from_my_working_sets()
			{
				WorkingSetListItemModel normalWorkingSetModel = null;
				WorkingSetListItemModel saleWorkingSetModel = null;
				SuitCaseTractModel3 tractModel = null;
				var county = TestObjects.AnyCounty;
				var court = TestObjects.AnyCourt;

				var caseWrapper = Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(x => normalWorkingSetModel = x)
					.NewSaleWorkingSet()
					.GetModel(x => saleWorkingSetModel = x)
					.NewSuit()
					.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
					.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
					.Set(x => x.FileDate = new DateTime(2011, 11, 8))
					.Set(x => x.CauseNumber = "C1234")
					.Save()
                    .ReturnToCase()
                    .NewTract()
					.Save()
					.GetModel(x => tractModel = x)
					.ReturnToCase();

				caseWrapper
                    .Edit()
					.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
					.Update()
                    .ReturnToCase()
                    .SetWorkingSetToAddCaseTo(saleWorkingSetModel.Id)
					.AddToWorkingSet()
					.GotoMyWorkingSets()
					.EditWorkingSet_ExpectSale(saleWorkingSetModel)
					.GoToAddTracts()
					.SelectTract(tractModel.Id)
					.AddTractsToSale()
					.GotoMyWorkingSets()
					.SelectWorkingSet(normalWorkingSetModel.Id)
					.SelectWorkingSet(saleWorkingSetModel.Id)
					.RemoveFromMyWorkingSets();

				var workingSets = Wrappers.Subcutaneous.Repository.GetAll<WorkingSet>().ToList();
				workingSets.Count.ShouldBeEqualTo(0);

				var sales = IoCUtility.GetInstance<IMediator>().GetAllSales().ToList();
				sales.Count.ShouldBeEqualTo(1);

				var caseSets = Wrappers.Subcutaneous.Repository.GetAll<CaseSet>().ToList();
				caseSets.Count.ShouldBeEqualTo(0);
			}
		}

		[TestFixture]
		public class SetWorkingSetAsActive : SubcutaneousIntegrationTestBase
		{
			[Test][Retry(2)]
			public void should_set_the_selected_working_set_as_active()
			{
				WorkingSetListItemModel firstWorkingSetModel = null;
				WorkingSetListItemModel secondWorkingSetModel = null;

				Wrappers.Subcutaneous
					.NewNormalWorkingSet()
					.GetModel(x => firstWorkingSetModel = x)
					.NewNormalWorkingSet()
					.GetModel(x => secondWorkingSetModel = x)
					.SetWorkingSetAsActive(firstWorkingSetModel.Id);

				var firstWorkingSet = Wrappers.Subcutaneous.Repository.TryGet<WorkingSet>(firstWorkingSetModel.Id)??new WorkingSet();
				var secondWorkingSet = Wrappers.Subcutaneous.Repository.TryGet<WorkingSet>(secondWorkingSetModel.Id)??new WorkingSet();
				firstWorkingSet.IsCurrent.ShouldBeTrue();
				secondWorkingSet.IsCurrent.ShouldBeFalse();
			}
		}
	}
}
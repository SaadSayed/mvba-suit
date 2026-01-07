using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class CaseSetWorkingSetModel
	{
		public int WorkingSetId;
		public int Id;
	}
	public class SubcutaneousWorkingSetListWrapper : SubcutaneousWrapperBase
	{
		private readonly List<int> _selectedWorkingSets = new List<int>();
		private WorkingSetListItemModel _workingSetListItemModel;
		private WorkingSetListModel _workingSetListModel;
		CreateSettingWorkingSetAngular.Request _addSettingWorkingSetModel;
		CreateSaleWorkingSetAngular.Request _addSaleWorkingSetModel;

        public WorkingSetListItemModel WorkingSetListItemModel => _workingSetListItemModel;

		public SubcutaneousWorkingSetListWrapper GetModel(Action<WorkingSetListItemModel> action)
		{
			action(_workingSetListItemModel);
			return this;
		}

		public SubcutaneousWorkingSetListWrapper GetAddWorkingSetModel(Action<CreateSettingWorkingSetAngular.Request> action)
		{
			action(_addSettingWorkingSetModel);
			return this;
        }

        public SubcutaneousWorkingSetListWrapper GetAddWorkingSetModel(Action<CreateSaleWorkingSetAngular.Request> action)
        {
            action(_addSaleWorkingSetModel);
            return this;
        }

        public SubcutaneousCaseSetWorkingSetEditWrapper GoToCaseList(WorkingSetListItemModel workingSetModel)
		{
			var workingSet = Subcutaneous.Repository.TryGet<WorkingSet>(workingSetModel.Id);
			workingSet.ShouldNotBeNull();
			var mediator = IoCUtility.GetInstance<IMediator>();
            Debug.Assert(workingSet != null, nameof(workingSet) + " != null");
            var caseSet = (CaseSet)workingSet.WorkingSetType.GetWorkingSetContainer(mediator, workingSet.ReferenceId);
            Debug.Assert(caseSet != null, nameof(caseSet) + " != null");
            var caseSetWorkingSetModel =  new CaseSetWorkingSetModel
				                             {
					                             WorkingSetId = workingSetModel.Id,
					                             Id = caseSet.Id
				                             };
			return new SubcutaneousCaseSetWorkingSetEditWrapper(caseSetWorkingSetModel);
        }

        public SubcutaneousSettingWorkingSetEditWrapper EditSetting()
        {
            var workingSet = Subcutaneous.Repository.TryGet<WorkingSet>(_workingSetListItemModel.Id);
            workingSet.ShouldNotBeNull();

            var settingModel = SubcutaneousSettingControllerWrapper.Edit(_workingSetListItemModel.ReferenceId.ToString());
            return new SubcutaneousSettingWorkingSetEditWrapper(settingModel);
        }

        public SubcutaneousSettingWorkingSetEditWrapper EditWorkingSet_ExpectSetting(WorkingSetListItemModel workingSetModel)
		{
			var workingSet = Subcutaneous.Repository.TryGet<WorkingSet>(workingSetModel.Id);
			workingSet.ShouldNotBeNull();
            
			var settingModel = SubcutaneousSettingControllerWrapper.Edit(workingSetModel.ReferenceId.ToString());
            return new SubcutaneousSettingWorkingSetEditWrapper(settingModel);
		}

		public SubcutaneousSaleWorkingSetEditWrapper EditWorkingSet_ExpectSale(WorkingSetListItemModel workingSetModel)
		{
			var workingSet = Subcutaneous.Repository.TryGet<WorkingSet>(workingSetModel.Id);
			workingSet.ShouldNotBeNull();
			var saleWorkingSetModel = SubcutaneousSaleControllerWrapper.Edit(workingSetModel.ReferenceId.ToString());
			return new SubcutaneousSaleWorkingSetEditWrapper(saleWorkingSetModel);
		}

		public SubcutaneousWorkingSetListWrapper NewSettingWorkingSet(DateTime? judgmentDate = null, string name = null)
		{
			return NewSettingWorkingSet(SettingType.Mvba, judgmentDate ?? new DateTime(2011, 10, 26),TestObjects.AnyCounty, SettingLocationType.IndividualCourt, name: name ?? "Setting-Name");
		}

		public SubcutaneousWorkingSetListWrapper NewSettingWorkingSet(SettingType settingType, DateTime judgmentDate, County county, SettingLocationType locationType, string otherLocation = "", string name = "Setting-Name")
		{
			_addSettingWorkingSetModel = new CreateSettingWorkingSetAngular.Request
			{
				Name = name,
                // ReSharper disable once AssignNullToNotNullAttribute
                SelectedSettingType = GetSettingTypesDropDownList.GetItem(settingType).Key,
				SettingDate = judgmentDate.ToString(),
                SelectedCounty = GetCountiesDropDownList.GetItem(county).Key,
                SelectedSettingLocation = GetSettingLocationTypesDropDownList.GetItem(locationType).Key,
				OtherLocation = otherLocation ?? ""
			};
			var result = SubcutaneousWorkingSetsControllerWrapper.CreateSettingWorkingSet(_addSettingWorkingSetModel);
            result.Alert.IsSuccess();
            result.Alert.Text.ShouldBeEqualTo($"{WorkingSetType.Setting.Description} working set was successfully created.");
            _workingSetListModel = SubcutaneousWorkingSetsControllerWrapper.List();

            PopulateWorkingSetModel(_addSettingWorkingSetModel.Name);
			return this;
		}

		public SubcutaneousWorkingSetListWrapper NewNormalWorkingSet()
		{
			var workingSetModel = new CreateNormalWorkingSetAngular.Request
				                      {
					                      Name = "WorkingSet "+Guid.NewGuid()
				                      };

			var userSelectedCases = Subcutaneous.Repository.GetAll<UserSelectedCase>();
			userSelectedCases.ForEach(Subcutaneous.Repository.Delete);
			var result = SubcutaneousWorkingSetsControllerWrapper.CreateNormalWorkingSet(workingSetModel);
            result.Alert.IsSuccess();
            result.Alert.Text.ShouldBeEqualTo($"{WorkingSetType.Normal.Description} working set was successfully created.");

            _workingSetListModel = SubcutaneousWorkingSetsControllerWrapper.List();
			PopulateWorkingSetModel(workingSetModel.Name);
			return this;
		}

		public SubcutaneousWorkingSetListWrapper NewSaleWorkingSet()
		{
			return NewSaleWorkingSet(new DateTime(2011, 10, 26),TestObjects.AnyCounty);
		}

		public SubcutaneousWorkingSetListWrapper NewSaleWorkingSet(DateTime saleDate, County county, string name=null)
		{
			if (name is null)
			{
				name = "Sale WorkingSet " + Guid.NewGuid();
			}
			_addSaleWorkingSetModel = new CreateSaleWorkingSetAngular.Request
				                      {
					                      Name = name,
                                          SelectedCounty = GetCountiesDropDownList.GetItem(county).Key,
					                      SaleDate = saleDate.ToString()
				                      };
			var result = SubcutaneousWorkingSetsControllerWrapper.CreateSaleWorkingSet(_addSaleWorkingSetModel);
            result.Alert.IsSuccess();
            result.Alert.Text.ShouldBeEqualTo($"{WorkingSetType.Sale.Description} working set was successfully created.");
            _workingSetListModel = SubcutaneousWorkingSetsControllerWrapper.List();

            PopulateWorkingSetModel(_addSaleWorkingSetModel.Name);
			return this;
		}

		public SubcutaneousSuitCaseNewPageWrapper NewSuit()
		{
			return Subcutaneous.NewSuit();
		}

		public SubcutaneousSuitCaseNewPageWrapper NewTaxWarrant()
		{
			return Subcutaneous.NewTaxWarrant();
		}

		public SubcutaneousWorkingSetListWrapper NormalizeDisplayOrderNumbers(IEnumerable<int> workingSetIds)
		{
			var displayOrderModel = new DisplayOrderModel
			{
				SortOrder = workingSetIds.ToList()
			};
			_workingSetListModel = SubcutaneousWorkingSetsControllerWrapper.Sort(displayOrderModel, "Successfully re-ordered the working sets");
			return this;
		}

		private void PopulateWorkingSetModel(string name)
		{
			_workingSetListItemModel = _workingSetListModel.Items.FirstOrDefault(x => x.Name == name && x.Current);
		}

		public SubcutaneousWorkingSetListWrapper RemoveFromMyWorkingSets()
		{
			var workingSetsListModel = new CheckBoxListFormData
			{
				ItemIds = _selectedWorkingSets.Select(x=>x.ToString()).ToList()
			};

			var alert = SubcutaneousWorkingSetsControllerWrapper.RemoveMultiple(workingSetsListModel);
			alert.IsSuccess().ShouldBeTrue();
			alert.Text.ShouldBeEqualTo("Working sets were successfully removed.");
			return this;
		}

		public SubcutaneousWorkingSetListWrapper SelectWorkingSet(int id)
		{
			_selectedWorkingSets.Add(id);
			return this;
		}

		public SubcutaneousWorkingSetListWrapper SetWorkingSetAsActive(int workingSetId)
		{
			var defaultWorkingSetModel = new DefaultWorkingSetModel
			{
				DefaultWorkingSetId = workingSetId
			};
			var model = SubcutaneousWorkingSetsControllerWrapper.SetActive(defaultWorkingSetModel);
			model.Alert.IsSuccess();
			model.Alert.Text.ShouldContain("is set to active working set.");
			_workingSetListItemModel = _workingSetListModel.Items.FirstOrDefault(x => x.Id == workingSetId);
			return this;
		}
	}
}
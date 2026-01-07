using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousSettingWorkingSetPostJudgmentsWrapper : SubcutaneousWrapperBase
	{
		private readonly SettingOperationModel _settingOperationModel;

		public SubcutaneousSettingWorkingSetPostJudgmentsWrapper(SettingOperationModel settingOperationModel)
		{
			_settingOperationModel = settingOperationModel;
		}

		public SubcutaneousSettingWorkingSetPostJudgmentsWrapper PostJudgments()
        {
            SubcutaneousSettingControllerWrapper.PostJudgments(_settingOperationModel);
            return new SubcutaneousSettingWorkingSetPostJudgmentsWrapper(_settingOperationModel);
        }

        public SubcutaneousSettingWorkingSetPostJudgmentsWrapper ReverseJudgments()
        {
            SubcutaneousSettingControllerWrapper.ReverseJudgments(_settingOperationModel);
            return new SubcutaneousSettingWorkingSetPostJudgmentsWrapper(_settingOperationModel);
        }

		public SubcutaneousSettingWorkingSetEditWrapper ReturnToJudgment()
		{
			return new SubcutaneousSettingWorkingSetEditWrapper(new SettingModel
			{
				Id = _settingOperationModel.Id.ToInt32()
			});
		}

		public SubcutaneousSettingWorkingSetPostJudgmentsWrapper SelectCase(int settingCaseId)
		{
            if (!_settingOperationModel.SettingCases.Select(x => x.Id).Contains(settingCaseId))
            {
                _settingOperationModel.SettingCases.Add(new SettingIdAndStatusKey{Id = settingCaseId});
            }
			return this;
		}

		public SubcutaneousSettingWorkingSetPostJudgmentsWrapper Set(Action<SettingOperationModel> action)
		{
			action(_settingOperationModel);
			return this;
		}
	}
    public class SettingOperationModel : IHaveSettingAfterActionFieldsWithReason
    {
        public string Id { get; set; } = "";
        public string ReasonToRemoveCaseFromSetting { get; set; }
        public DateTime SettingDate { get; set; }
        public IList<SettingIdAndStatusKey> SettingCases { get; set; } = new List<SettingIdAndStatusKey>();
    }

    public class SubcutaneousSettingWorkingRemoveCasesFromJudgmentsWrapper : SubcutaneousWrapperBase
	{
		private readonly SettingOperationModel _settingOperationModel;

		public SubcutaneousSettingWorkingRemoveCasesFromJudgmentsWrapper(SettingOperationModel settingOperationModel)
		{
			_settingOperationModel = settingOperationModel;
		}

		public SubcutaneousSettingWorkingSetEditWrapper RemoveCaseFromSettingWorkingSet(SuitCaseEditModel @case)
		{
            var setting = Subcutaneous.Repository.TryGet<Setting>(_settingOperationModel.Id.ToInt32())??new Setting();
            var settingCases = setting.Cases;
			var settingCase = settingCases.FirstOrDefault(x => x.Case.Id == @case.Id.ToInt32());
            if (!(settingCase is null) && !_settingOperationModel.SettingCases.Select(x => x.Id).Contains(settingCase.Id))
            {
                _settingOperationModel.SettingCases.Add(new SettingIdAndStatusKey{Id = settingCase.Id});
            }
            SubcutaneousSettingControllerWrapper.RemoveCases(_settingOperationModel);

			return new SubcutaneousSettingWorkingSetEditWrapper(new SettingModel
			{
				Id = _settingOperationModel.Id.ToInt32()
			});
		}

        public SubcutaneousSettingWorkingRemoveCasesFromJudgmentsWrapper SelectCase(int settingCaseId)
		{
            if (!_settingOperationModel.SettingCases.Select(x => x.Id).Contains(settingCaseId))
            {
                _settingOperationModel.SettingCases.Add(new SettingIdAndStatusKey { Id = settingCaseId });
            }
			return this;
		}

		public SubcutaneousSettingWorkingRemoveCasesFromJudgmentsWrapper Set(Action<SettingOperationModel> action)
		{
			action(_settingOperationModel);
			return this;
		}
	}

	public class SubcutaneousSettingWorkingReinstateCasesInJudgmentsWrapper : SubcutaneousWrapperBase
	{
		private readonly SettingOperationModel _settingOperationModel;

		public SubcutaneousSettingWorkingReinstateCasesInJudgmentsWrapper(SettingOperationModel settingOperationModel)
		{
			_settingOperationModel = settingOperationModel;
		}

		public SubcutaneousSettingWorkingSetEditWrapper ReinstateCase(SuitCaseEditModel @case, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
            var (setting, _) = IoCUtility.GetInstance<IMediator>().TryGetSettingOrAlert(_settingOperationModel.Id);
            if (setting is null)
            {
                setting = new Setting();
            }
            var settingCases = setting.Cases;
			var settingCase = settingCases.FirstOrDefault(x => x.Case.Id.ToString() == @case.Id);
			if (!(settingCase is null) && !_settingOperationModel.SettingCases.Select(x => x.Id).Contains(settingCase.Id))
			{
				_settingOperationModel.SettingCases.Add(new SettingIdAndStatusKey { Id = settingCase.Id });
			}

            SubcutaneousSettingControllerWrapper.ReinstateCases(_settingOperationModel, expectedMessage, expectSuccess, expectedStatusCode);

			return new SubcutaneousSettingWorkingSetEditWrapper(new SettingModel
			{
				Id = _settingOperationModel.Id.ToInt32()
			});
		}

		public SubcutaneousSettingWorkingReinstateCasesInJudgmentsWrapper SelectCase(int settingCaseId)
		{
		    if (!_settingOperationModel.SettingCases.Select(x => x.Id).Contains(settingCaseId))
		    {
		        _settingOperationModel.SettingCases.Add(new SettingIdAndStatusKey { Id = settingCaseId });
		    }
		    return this;
		}
	}

	public class SubcutaneousSettingWorkingSetEditWrapper : SubcutaneousWrapperBase
	{
		private readonly SettingModel _settingModel;
		private DisplayOrderModel _displayOrderModel;

		public SubcutaneousSettingWorkingSetEditWrapper(SettingModel settingModel)
		{
			_settingModel = settingModel;
		}

		public SubcutaneousSettingWorkingSetPostJudgmentsWrapper GoToPostJudgments()
		{
			return new SubcutaneousSettingWorkingSetPostJudgmentsWrapper(new SettingOperationModel
			{
				Id = _settingModel.Id.ToString()
			});
		}

        public SubcutaneousSettingWorkingSetPostJudgmentsWrapper GoToReverseJudgments()
		{
			return new SubcutaneousSettingWorkingSetPostJudgmentsWrapper(new SettingOperationModel
			{
				Id = _settingModel.Id.ToString()
			});
		}

		public SubcutaneousSettingWorkingSetEditWrapper GetDisplayOrderModel(Action<DisplayOrderModel> action)
		{
			action(_displayOrderModel);
			return this;
		}

		public SubcutaneousSettingWorkingSetEditWrapper NormalizeWorkingSetCaseDisplayOrderNumbers(int workingSetId)
		{
			var setting = Subcutaneous.Mediator.GetAllSettings().Single();

			_displayOrderModel = new DisplayOrderModel
			{
				Id = workingSetId
			};
			// set setting working set order
			setting.Cases.OrderByDescending(x => x.Id).ForEach(x => _displayOrderModel.SortOrder.Add(x.Id));
			SubcutaneousWorkingSetsControllerWrapper.SortCases(_displayOrderModel);
			return this;
		}

		public SubcutaneousSettingWorkingReinstateCasesInJudgmentsWrapper GoToReinstateCases()
		{
			return new SubcutaneousSettingWorkingReinstateCasesInJudgmentsWrapper(new SettingOperationModel
			{
				Id = _settingModel.Id.ToString()
			});
		}

		public SubcutaneousSettingWorkingRemoveCasesFromJudgmentsWrapper GoToRemoveCases()
		{
			return new SubcutaneousSettingWorkingRemoveCasesFromJudgmentsWrapper(new SettingOperationModel
			{
				Id = _settingModel.Id.ToString()
			});
		}

		public SubcutaneousSettingWorkingSetGenerateDocumentsWrapper GotoGenerateDocuments()
		{
			var documentCategoriesModel = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(DocumentSelectionType.Setting.Key);
			return new SubcutaneousSettingWorkingSetGenerateDocumentsWrapper(_settingModel.Id, documentCategoriesModel);
		}

		public SubcutaneousSettingWorkingSetEditWrapper RemoveFromMyWorkingSets()
        {
            SubcutaneousWorkingSetsControllerWrapper.Remove(new ModelWithIntId{Id = _settingModel.WorkingSet.Id});
            return this;
        }

		public SubcutaneousSettingWorkingSetEditWrapper Update()
		{
            _settingModel.Id.ShouldBeGreaterThan(0, "call .Save() instead of .Update() for new");
            SubcutaneousSettingControllerWrapper.Update(_settingModel);
			return this;
		}

		public SubcutaneousSettingWorkingSetEditWrapper UpdateCase(SuitCaseEditModel caseModel, JudgmentType judgmentType, decimal courtCosts)
		{
		    if (!_settingModel.SettingCases.Select(x => x.CaseId.ToString()).Contains(caseModel.Id))
		    {
		        _settingModel.SettingCases.Add(new SettingCaseModel2
		        {
					CaseId = caseModel.Id,
					JudgmentType = new SemanticDropDownListModel
					{
						SelectedValue = GetJudgmentTypesDropDownList.GetItem(judgmentType)
					},
					CourtCosts = courtCosts
		        });
		    }
            else
            {
                var @case = _settingModel.SettingCases.Single(x => x.CaseId == caseModel.Id);
                @case.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(judgmentType);
                @case.CourtCosts = courtCosts;
            }
		    return this;
		}

		public SubcutaneousSettingWorkingSetEditWrapper SelectCase(SuitCaseEditModel caseModel)
		{
		    if (!_settingModel.SettingCases.Select(x => x.CaseId).Contains(caseModel.Id))
		    {
		        _settingModel.SettingCases.Add(new SettingCaseModel2
		        {
					CaseId = caseModel.Id
		        });
		    }
		    return this;
		}

		public SubcutaneousSettingWorkingSetEditWrapper Set(Action<SettingModel> action)
		{
			action(_settingModel);
			return this;
		}
	}
}
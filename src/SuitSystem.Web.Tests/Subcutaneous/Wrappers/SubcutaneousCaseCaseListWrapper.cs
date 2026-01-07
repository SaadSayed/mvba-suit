using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseCaseListWrapper : SubcutaneousWrapperBase
    {
		private readonly WorkingSetCasesModel _caseListModel;

		public SubcutaneousCaseCaseListWrapper(WorkingSetCasesModel caseListModel)
		{
			_caseListModel = caseListModel;
		}

		public SubcutaneousCaseCaseListWrapper AddMultipleCasesToActiveWorkingSet()
		{
			var result = SubcutaneousWorkingSetsControllerWrapper.AddToWorkingSet(_caseListModel);
			WriteToConsole("result of adding to WorkingSet: " + result.Alert.Text);
			return this;
		}

		public SubcutaneousSuitCaseNewPageWrapper NewSuit()
		{
			return Subcutaneous.NewSuit();
		}

	    public SubcutaneousCaseCaseListWrapper SetWorkingSetToAddCaseTo(int workingSetId)
		{
			_caseListModel.WorkingSetId = workingSetId;
			return this;
		}

		public SubcutaneousCaseCaseListWrapper AddCase(string caseId)
		{
			_caseListModel.CaseIds.Add(caseId);
			return this;
		}
	}
}
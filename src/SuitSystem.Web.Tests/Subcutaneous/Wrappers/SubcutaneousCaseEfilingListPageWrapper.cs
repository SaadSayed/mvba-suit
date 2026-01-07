using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
    public class SubcutaneousCaseEfilingListPageWrapper
    {
        private readonly EFilingEnvelopesOfCaseModel _model;

        public SubcutaneousCaseEfilingListPageWrapper(EFilingEnvelopesOfCaseModel model)
        {
            _model = model;
        }

        public SubcutaneousCaseEfilingNewEnvelopePageWrapper CreateNewFilingEnvelope(string errorMessage=null, bool expectSuccess=true)
        {
            var model = SubcutaneousEFileTexasFilingEnvelopesControllerWrapper.New(_model.CaseId.ToString(), errorMessage, expectSuccess);
            return new SubcutaneousCaseEfilingNewEnvelopePageWrapper(model);
        }
    }
}
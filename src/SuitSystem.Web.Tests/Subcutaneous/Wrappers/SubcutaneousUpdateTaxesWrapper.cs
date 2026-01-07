using System.Collections.Generic;

using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousUpdateTaxesWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly List<TaxRecordTaxAngularModel> _taxRecords;
		readonly SaveUpdatedSuitCaseTaxesAngular.Request _taxUpdateModel;

		public SubcutaneousUpdateTaxesWrapper(string caseId, string caseIdentifier, List<TaxRecordTaxAngularModel> taxRecords)
			: base(caseIdentifier)
		{
			_taxRecords = taxRecords;
			_taxUpdateModel = new SaveUpdatedSuitCaseTaxesAngular.Request
			{
				Id = caseId
			};
		}

		public SubcutaneousUpdateTaxesWrapper CheckAllTaxRecords()
		{
			foreach (var taxRecord in _taxRecords)
			{
				_taxUpdateModel.ItemIds.Add(taxRecord.Id);
			}
			return this;
		}

		public SubcutaneousUpdateTaxesWrapper Save()
        {
            SubcutaneousCaseControllerWrapper.UpdateTaxes(_taxUpdateModel);
            return this;
        }
	}
}
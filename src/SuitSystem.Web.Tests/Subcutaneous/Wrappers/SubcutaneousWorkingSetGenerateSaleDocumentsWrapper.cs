using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousWorkingSetGenerateSaleDocumentsWrapper : SubcutaneousWrapperBase
	{
		private readonly int _saleId;
		private readonly DocumentCategoriesModel _documentCategoriesModel;
		private DocumentSelectorModel2 _documentSelectorModel;

		public SubcutaneousWorkingSetGenerateSaleDocumentsWrapper(int saleId, DocumentCategoriesModel documentCategoriesModel)
		{
			_saleId = saleId;
			_documentCategoriesModel = documentCategoriesModel;
		}

		public SubcutaneousWorkingSetGenerateSaleDocumentsDetailWrapper SelectSale()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.Sales);
			_documentSelectorModel = GetModel();
			return new SubcutaneousWorkingSetGenerateSaleDocumentsDetailWrapper(_documentSelectorModel);
		}

		private DocumentSelectorModel2 GetModel()
		{
			var model = new DocumentSelectorModel2
			{
				DocumentCategory = _documentCategoriesModel.DocumentCategory.SelectedValue?.Key,
				DocumentTypes = new List<string>(),
				EntityId = _saleId,
				EntityType = DocumentSelectionType.Sale.Key
			};
			return model;
		}
	}
}
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.TemplateGeneration.DocumentSelection;

namespace SuitSystem.Web.Tests.TemplateGeneration.DocumentSelection
{
	[UsedImplicitly]
	public class DocumentSelectorTests
	{
		[TestFixture]
		public class When_asked_to_get_sale_document_type
		{
			private DocumentCategory _documentCategory;
			private DocumentSelectionType _documentSelectionType;
			private List<DocumentType> _documentTypes;

			[SetUp]
			public void BeforeEachTest()
			{
				_documentCategory = DocumentCategory.Sales;
			}

			[Test][Retry(2)]
			public void Should_return_all_sale_document_types_for_sale_selection_type()
			{
				Test.Given(_documentCategory)
					.When(Asked_to_get_document_types)
					.With(Sale_selection_type)
					.Should(Return_all_sale_document_types)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_return_order_of_sale_document_types_for_case_selection_type()
			{
				Test.Given(_documentCategory)
					.When(Asked_to_get_document_types)
					.With(Case_selection_type)
					.Should(Return_only_order_of_sale_document_type)
					.Verify();
			}

			private void Asked_to_get_document_types()
			{
				_documentTypes = _documentCategory.GetDocumentTypes(_documentSelectionType).ToList();
			}

			private void Case_selection_type()
			{
				_documentSelectionType = DocumentSelectionType.Case;
			}

			private void Return_all_sale_document_types()
			{
				var saleDocumentTypes = DocumentCategory.Sales.DisplayDocuments.ToList();
				_documentTypes.Count.ShouldBeEqualTo(saleDocumentTypes.Count);
			}

			private void Return_only_order_of_sale_document_type()
			{
				_documentTypes.Count.ShouldBeEqualTo(1);
				_documentTypes.First().ShouldBeEqualTo(DocumentType.OrderOfSale);
			}

			private void Sale_selection_type()
			{
				_documentSelectionType = DocumentSelectionType.Sale;
			}
		}
	}
}
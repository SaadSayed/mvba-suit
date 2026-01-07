using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.DocumentSelectionControllerTests
{
    [TestFixture]
    public class When_asked_to_GetSelectionTypeCategories : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            ClearRavenDb();

            base.Before_Each_Test();
        }

        [Test][Retry(2)]
        public void Given__case__is_requested__should_only_contain_suit_case_document_categories()
        {
            var documentSelectionType = DocumentSelectionType.Case;

            var items = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(documentSelectionType.Key);
            items.ShouldNotBeNull();
            items.DocumentCategories.Count.ShouldBeEqualTo(documentSelectionType.DisplayDocumentCategories.Length);
            var generatedKeys = items.DocumentCategories.Select(x => x.Category.Key).ToHashSet();
            foreach (var category in documentSelectionType.DisplayDocumentCategories)
            {
                generatedKeys.Contains(category.Key).ShouldBeTrue();
            }

            generatedKeys = items.DocumentCategory.Values.Select(x => x.Key).ToHashSet();
            foreach (var category in documentSelectionType.DisplayDocumentCategories)
            {
                generatedKeys.Contains(category.Key).ShouldBeTrue();
            }
        }

        [Test][Retry(2)]
        public void Given__bankruptcy__is_requested__should_only_contain_bankruptcy_case_document_categories()
        {
            var documentSelectionType = DocumentSelectionType.BankruptcyCase;

            var items = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(documentSelectionType.Key);
            items.ShouldNotBeNull();
            items.DocumentCategories.Count.ShouldBeEqualTo(documentSelectionType.DisplayDocumentCategories.Length);
            var generatedKeys = items.DocumentCategories.Select(x => x.Category.Key).ToHashSet();
            foreach (var category in documentSelectionType.DisplayDocumentCategories)
            {
                generatedKeys.Contains(category.Key).ShouldBeTrue();
            }

            generatedKeys = items.DocumentCategory.Values.Select(x => x.Key).ToHashSet();
            foreach (var category in documentSelectionType.DisplayDocumentCategories)
            {
                generatedKeys.Contains(category.Key).ShouldBeTrue();
            }
        }

        [Test][Retry(2)]
        public void Given__sale__is_requested__should_only_contain_sale_document_categories()
        {
            var documentSelectionType = DocumentSelectionType.Sale;

            var items = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(documentSelectionType.Key);
            items.ShouldNotBeNull();
            items.DocumentCategories.Count.ShouldBeEqualTo(documentSelectionType.DisplayDocumentCategories.Length);
            var generatedKeys = items.DocumentCategories.Select(x => x.Category.Key).ToHashSet();
            foreach (var category in documentSelectionType.DisplayDocumentCategories)
            {
                generatedKeys.Contains(category.Key).ShouldBeTrue();
            }

            generatedKeys = items.DocumentCategory.Values.Select(x => x.Key).ToHashSet();
            foreach (var category in documentSelectionType.DisplayDocumentCategories)
            {
                generatedKeys.Contains(category.Key).ShouldBeTrue();
            }
        }

        [Test][Retry(2)]
        public void Given__setting__is_requested__should_only_contain_setting_document_categories()
        {
            var documentSelectionType = DocumentSelectionType.Setting;

            var items = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(documentSelectionType.Key);
            items.ShouldNotBeNull();
            items.DocumentCategories.Count.ShouldBeEqualTo(documentSelectionType.DisplayDocumentCategories.Length);
            var generatedKeys = items.DocumentCategories.Select(x => x.Category.Key).ToHashSet();
            foreach (var category in documentSelectionType.DisplayDocumentCategories)
            {
                generatedKeys.Contains(category.Key).ShouldBeTrue();
            }

            generatedKeys = items.DocumentCategory.Values.Select(x => x.Key).ToHashSet();
            foreach (var category in documentSelectionType.DisplayDocumentCategories)
            {
                generatedKeys.Contains(category.Key).ShouldBeTrue();
            }
        }

        [Test][Retry(2)]
        public void Given__tax_warrant__is_requested__should_only_contain_tax_warrant_document_categories()
        {
            var documentSelectionType = DocumentSelectionType.Setting;

            var items = SubcutaneousDocumentSelectionControllerWrapper.GetSelectionTypeCategories(documentSelectionType.Key);
            items.ShouldNotBeNull();
            items.DocumentCategories.Count.ShouldBeEqualTo(documentSelectionType.DisplayDocumentCategories.Length);
            var generatedKeys = items.DocumentCategories.Select(x => x.Category.Key).ToHashSet();
            foreach (var category in documentSelectionType.DisplayDocumentCategories)
            {
                generatedKeys.Contains(category.Key).ShouldBeTrue();
            }

            generatedKeys = items.DocumentCategory.Values.Select(x => x.Key).ToHashSet();
            foreach (var category in documentSelectionType.DisplayDocumentCategories)
            {
                generatedKeys.Contains(category.Key).ShouldBeTrue();
            }
        }
    }
}
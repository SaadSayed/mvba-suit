using System;
using System.Collections.Generic;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using MvbaMapper;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SaleExportGenerationStep : ISaleExportGenerationStep
    {
        private readonly IMediator _mediator;
        private readonly ISingleCaseTemplateDataConverter _singleCaseTemplateDataConverter;

        [System.Diagnostics.DebuggerStepThrough]
        public SaleExportGenerationStep(
            ISingleCaseTemplateDataConverter singleCaseTemplateDataConverter,
            IMediator mediator)
        {
            _singleCaseTemplateDataConverter = singleCaseTemplateDataConverter;
            _mediator = mediator;
        }

        public Notification Execute(TemplateData templateData, SelectedData selectedData)
        {
            var saleTemplateData = _singleCaseTemplateDataConverter.Convert<SaleTemplateData>(templateData, selectedData);
            var notification = CanGenerateSaleDocument.GetFor(selectedData.DocumentType).CanGenerateDocument(saleTemplateData);
            if (!notification.IsValid)
            {
                return notification;
            }

            var columnsInOrder = new[]
            {
                "Lot #",
                "Title",
                "Category",
                "Featured",
                "Quantity Available",
                "Starting Bid",
                "Description",
                "Seller",
                "Taxable",
                "Premium",
                "Tax Premium Only",
                "Reserve Price",
                "Extra Info",
                "No CC Payment"
            };

            var anyTractsMissingMinimumBid = saleTemplateData.SaleTracts.Concat(saleTemplateData.ReSaleTracts.Select(x => x.MapTo<SaleTractModelForTemplates>())).Any(x => string.IsNullOrEmpty(x.MinimumBid));

            var converters = new Dictionary<string, Func<SaleTemplateData, SaleTractModelForTemplates, int, bool, string>>
            {
                { "Lot #", (std, st, index, isResale) => index.ToString() },
                {
                    "Title", (std, st, index, isResale) =>
                        "Account No. " + st.AccountNumber + " - " + st.Description
                        + " ::::: "
                        + "Suit No. " + st.TitleStyling.CauseNumber
                        + (st.HasSitusAddress ? " ::::: Approximate Property Address: " + st.SitusAddress : "")
                },
                { "Category", (std, st, index, isResale) => "" },
                { "Featured", (std, st, index, isResale) => "N" },
                { "Quantity Available", (std, st, index, isResale) => "1" },
                { "Starting Bid", (std, st, index, isResale) => st.MinimumBid.Replace("$", "").Replace(",", "") },
                {
                    "Description", (std, st, index, isResale) =>
                        "Account No. " + st.AccountNumber
                                       + ", " + st.Description + (st.HasDeedReference ? " (" + st.DeedReference + ")" : "")
                                       + " ::::: "
                                       + "Suit No. " + st.TitleStyling.CauseNumber
                                       + ", " + st.TitleStyling.PlaintiffStyling + " v " + st.TitleStyling.DefendantStyling
                                       + ", Judgment Through Tax Year " + st.JudgmentThroughTaxYear
                                       + (isResale ? " (Resale Property)" : "")
                                       + (st.HasSitusAddress ? " ::::: Approximate Property Address: " + st.SitusAddress : "")
                },
                { "Seller", (std, st, index, isResale) => "" },
                { "Taxable", (std, st, index, isResale) => "N" },
                { "Premium", (std, st, index, isResale) => "" },
                { "Tax Premium Only", (std, st, index, isResale) => "N" },
                { "Reserve Price", (std, st, index, isResale) => "" },
                { "Extra Info", (std, st, index, isResale) => std.SaleType == SaleType.CatalogOnly.Key ? st.MinimumBid.Length > 0 ? "Minimum Bid: " + st.MinimumBid : "Minimum Bid: TBD" : "" },
                { "No CC Payment", (std, st, index, isResale) => "Y" }
            };

            var convertersInOrder = columnsInOrder.Select(x => converters[x]).ToArray();
            var headingsDict = Enumerable.Range(0, columnsInOrder.Length)
                .ToDictionary(headingIndex => columnsInOrder[headingIndex], fieldIndex => fieldIndex);

            var records = saleTemplateData.SaleTracts
                .Where(x => saleTemplateData.SaleType == SaleType.CatalogOnly.Key || !string.IsNullOrEmpty(x.MinimumBid))
                .Select((x, i) => { return new Record(convertersInOrder.Select(f => f(saleTemplateData, x, 1 + i, false)).ToArray(), headingsDict); })
                .ToList();

            var resaleRecords = saleTemplateData.ReSaleTracts
                .Where(x => saleTemplateData.SaleType == SaleType.CatalogOnly.Key || !string.IsNullOrEmpty(x.MinimumBid))
                .Select(x => x.MapTo<SaleTractModelForTemplates>())
                .Select((x, i) => { return new Record(convertersInOrder.Select(f => f(saleTemplateData, x, 1 + i + records.Count, true)).ToArray(), headingsDict); });

            var outFilePath = _mediator.Send(new GetSaleTemplateFileName.Request(templateData, selectedData.DocumentType, templateData.Sale)).Result.Replace(".docx", ".csv");

            _mediator.Send(new WriteRecordsToCsvFile.Request(records.Concat(resaleRecords), outFilePath)).Wait();

            if (saleTemplateData.SaleType == SaleType.Online.Key && anyTractsMissingMinimumBid)
            {
                return Notification.WarningFor("Tracts without a minimum bid have been excluded from this file.");
            }

            return Notification.Empty;
        }
    }
}
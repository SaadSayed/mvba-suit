using System.Collections.Generic;
using System.Linq;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.TemplateGeneration.DocumentSelection
{
    public static class DocumentSelectionTypeExtensions
    {
        public static IEnumerable<Tract> GetOrderOfSaleTracts(this DocumentSelectionType documentSelectionType, IMediator mediator, int id, bool includeWithdrawnTracts, DocumentSelectionReferrerType referrerType = null)
        {
            // order of sale tracts when generating document through sale working set
            if (documentSelectionType == DocumentSelectionType.Sale)
            {
                var sale = mediator.TryGetSale(id) ?? new Sale();
                return sale.Tracts
                    .Where(x => !x.Tract.Inactive)
                    .Where(x => includeWithdrawnTracts || x.Status != TractSaleStatus.Withdrawn)
                    .Where(x => !x.Tract.IsReSale())
                    .Select(x => x.Tract);
            }

            if (referrerType is null)
            {
                return new List<Tract>();
            }

            // order of sale tracts when generating document through case or normal working set
            var user = mediator.CurrentUser();
            var orderedCases = referrerType.GetOrderedCases(mediator, user, id);

            return orderedCases
                .SelectMany(x => x.ActiveTracts);
        }

        public static IEnumerable<CaseAttorney> GetSaleAttorneys(this DocumentSelectionType documentSelectionType, IMediator mediator, IEnumerable<Defendant> saleDefendants, int id)
        {
            if (documentSelectionType != DocumentSelectionType.Sale)
            {
                return new List<CaseAttorney>();
            }

            var sale = mediator.TryGetSale(id) ?? new Sale();

            var saleCases = sale.ActiveTracts
                .Select(x => x.Tract)
                .Select(x => x.Case)
                .Distinct().Select((x, i) => new
                {
                    Case = x,
                    DisplayOrder = i
                }).ToDictionary(x => x.Case, x => x.DisplayOrder);

            return mediator
                .Send(new GetCaseAttorneys.Request(saleDefendants.Select(x => x.Case).Distinct())).Result
                .OrderBy(x => saleCases[x.Case])
                .ThenBy(x => x.Attorney.Name)
                .ToList();
        }

        public static IEnumerable<Defendant> GetSaleDefendants(this DocumentSelectionType documentSelectionType, IMediator mediator, int id)
        {
            if (documentSelectionType != DocumentSelectionType.Sale)
            {
                return new List<Defendant>();
            }

            var sale = mediator.TryGetSale(id) ?? new Sale();

            var saleCaseDisplayOrderNumberLookup = sale.Cases
                .GroupBy(x => x.Case)
                .Select(x => x.First())
                .Select(x => new
                {
                    x.Case,
                    DisplayOrder = x.DisplayOrderNumber
                })
                .ToDictionary(x => x.Case, x => x.DisplayOrder);

            return sale.ActiveTracts
                .Where(x => !x.IsReSale())
                .Select(x => x.Tract)
                .SelectMany(x => x.ActiveDefendants)
                .Where(x => x.ServiceType != ServiceType.CitationByPosting)
                .Where(x => x.ServiceType != ServiceType.CitationByPublication)
                .Distinct()
                .Where(x => saleCaseDisplayOrderNumberLookup.ContainsKey(x.Case))
                .OrderBy(x => saleCaseDisplayOrderNumberLookup[x.Case])
                .ThenBy(x => x.DisplayOrderNumber);
        }

        public static IEnumerable<Tract> GetSaleTracts(this DocumentSelectionType documentSelectionType, IMediator mediator, int id, bool includeWithdrawnTracts)
        {
            if (documentSelectionType != DocumentSelectionType.Sale)
            {
                return new List<Tract>();
            }

            var sale = mediator.TryGetSale(id) ?? new Sale();
            return sale.Tracts
                .Where(x => !x.Tract.Inactive)
                .Where(x => includeWithdrawnTracts || x.Status != TractSaleStatus.Withdrawn)
                .Select(x => x.Tract);
        }
    }
}
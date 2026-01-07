using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SelectOptionsForTractsMergeAngular : RequestHandler<SelectOptionsForTractsMergeAngular.Request, MergeTractsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SelectOptionsForTractsMergeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private MergeTractsModel SelectOptions(Case @case, ICollection<int> tractPropertyAccountIds)
        {
            var tracts = @case.ActiveTracts
                .SelectMany(x => x.TractPropertyAccounts)
                .Where(x => tractPropertyAccountIds.Contains(x.Id))
                .Select(x => x.Tract)
                .ToHashSet();
            var mergeTractsModel = new MergeTractsModel();
            mergeTractsModel.LegalDescription = new SemanticDropDownListModel
            {
                Values = tracts.Where(x => !(x.LegalDescription is null)).Select(GetLegalDescriptionItem)
                    .GroupBy(x=>x.Value).Select(x=>x.First()) // remove duplicates
                    .ToList(),
                SelectedValue = GetLegalDescriptionItem(tracts.FirstOrDefault(x => !(x.LegalDescription is null)))
            };
            mergeTractsModel.DeedReference = new SemanticDropDownListModel
            {
                Values = tracts.Where(x => !(x.DeedReference is null)).Select(GetDeedReferenceItem)
                    .GroupBy(x => x.Value).Select(x => x.First()) // remove duplicates
                    .ToList(),
                SelectedValue = GetDeedReferenceItem(tracts.FirstOrDefault(x => !(x.DeedReference is null)))
            };
            mergeTractsModel.MarketValue = new SemanticDropDownListModel
            {
                Values = tracts.OrderByDescending(x=>x.MarketValue).Select(GetMarketValueItem)
                    .GroupBy(x => x.Value).Select(x => x.First()) // remove duplicates
                    .ToList(),
            };
            mergeTractsModel.MarketValue.SelectedValue = mergeTractsModel.MarketValue.Values.FirstOrDefault();
            return mergeTractsModel;
        }

        public static DropDownListItemModel GetLegalDescriptionItem(Tract x)
        {
            if (x?.LegalDescription is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.LegalDescription, x.LegalDescription);
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetDeedReferenceItem(Tract x)
        {
            if (x?.DeedReference is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.DeedReference, x.DeedReference);
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetMarketValueItem(Tract x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.MarketValue.ToString(), x.MarketValue.ToString());
        }

        protected override MergeTractsModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new MergeTractsModel
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked

            var tractPropertyAccountIds = new HashSet<int>();
            foreach (var id in request.ItemIds)
            {
                var tractPropertyAccount = _mediator.GetTractPropertyAccount(id); // checked
                tractPropertyAccountIds.Add(tractPropertyAccount.Id);
            }
            return SelectOptions(@case, tractPropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MergeTractsModel>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(TractPropertyAccount)), ValidationFieldLabel("Tract Property Account")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; set; } = "";
        }
    }
}
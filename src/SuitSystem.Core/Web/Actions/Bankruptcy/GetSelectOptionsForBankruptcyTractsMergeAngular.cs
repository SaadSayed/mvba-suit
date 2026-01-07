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

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetSelectOptionsForBankruptcyTractsMergeAngular : RequestHandler<GetSelectOptionsForBankruptcyTractsMergeAngular.Request, MergeTractsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSelectOptionsForBankruptcyTractsMergeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static MergeTractsModel Get(BankruptcyCase bankruptcyCase, ICollection<int> bankruptcyPropertyAccountIds)
        {

            var tracts = bankruptcyCase.ActiveTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Where(x => bankruptcyPropertyAccountIds.Contains(x.Id))
                .Select(x => x.BankruptcyTract)
                .ToHashSet();
            return new MergeTractsModel
            {
                LegalDescription = new SemanticDropDownListModel
                {
                    Values = tracts.Where(x => !(x.LegalDescription is null)).Select(GetItem).ToList(),
                    SelectedValue = GetItem(tracts.FirstOrDefault(x => !(x.LegalDescription is null)))
                }
            };
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetItem(BankruptcyTract x)
        {
            if (x?.LegalDescription is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.LegalDescription, x.LegalDescription);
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

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked

            var bankruptcyPropertyAccountIds = new HashSet<int>();
            foreach (var id in request.ItemIds)
            {
                var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(id); // checked
                bankruptcyPropertyAccountIds.Add(bankruptcyPropertyAccount.Id);
            }

            return Get(bankruptcyCase, bankruptcyPropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MergeTractsModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase)), ValidationFieldLabel("Case")]
            public string Id { get; set; } = "";
        }
    }
}
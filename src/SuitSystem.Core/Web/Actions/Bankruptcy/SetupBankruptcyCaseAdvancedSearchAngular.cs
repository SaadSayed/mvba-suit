using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class SetupBankruptcyCaseAdvancedSearchAngular : RequestHandler<SetupBankruptcyCaseAdvancedSearchAngular.Request, BankruptcyCaseSearchModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupBankruptcyCaseAdvancedSearchAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseSearchModel Get()
        {
            var searchModel = new BankruptcyCaseSearchModel
            {
                ChapterTypes = new MultiSelectModel
                {
                    Values = _mediator.Send(new GetChapterTypesDropDownList.Request()).Result.Values.ToKeyValue().ToList()
                },
                BankruptcyStatusTypes = new MultiSelectModel
                {
                    Values = _mediator.Send(new GetBankruptcyStatusTypesDropDownList.Request()).Result.Values.ToKeyValue().ToList()
                },
                Claimants = new MultiSelectModel
                {
                    Values = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x, false)).ToList()
                },
                ClaimantType = _mediator.Send(new GetClaimantTypesRadioButtonList.Request(ClaimantType.Claimant)).Result,
                AssetTypes = AssetTypeForSearch.GetAll().Select(x => new KeyValue(x.Key, x.Description)).ToList(),
                ActivityTypes = new MultiSelectModel
                {
                    Values = _mediator.Send(new GetDocumentTypesDropDownList.Request(category:DocumentCategory.BankruptcyClaims)).Result.Values.ToKeyValue().ToList()
                },
                SortBy = _mediator.Send(new GetBankruptcySearchSortBysRadioButtonList.Request(BankruptcySearchSortBy.DateFiled)).Result,
                Courts = new MultiSelectModel
                {
                    Values = _mediator.GetAllBankruptcyCourts()
                        .OrderBy(x => x.State == State.Texas ? 0 : 1)
                        .ThenBy(x => x.State.Description)
                        .ThenBy(x => x.District)
                        .ThenBy(x => x.Division)
                        .Select(x => new KeyValue(x.Id, x.GetAdvancedBankruptcySearchDescription()))
                        .ToList()
                }
            };
            searchModel.ActivityTypes.Values.AddRange(DocumentType.GetAll().Where(x => x.Category == DocumentCategory.BankruptcyObjectionsAndMotions).Select(x => new KeyValue(x.Key, x.Description)).ToList());
            return searchModel;
        }

        protected override BankruptcyCaseSearchModel Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseSearchModel>
        {
        }
    }
}
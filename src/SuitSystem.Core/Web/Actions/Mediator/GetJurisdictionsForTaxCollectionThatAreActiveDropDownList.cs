using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetJurisdictionsForTaxCollectionThatAreActiveDropDownList : RequestHandler<GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetJurisdictionsForTaxCollectionThatAreActiveDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        public static KeyValue GetItem(Jurisdiction x, bool includeOfflineStatus = true)
        {
            if (x is null)
            {
                return new KeyValue();
            }

            return new KeyValue(x.Id, x.Key, includeOfflineStatus ? x.GetContractSortNameWithOfflineStatus() : x.ContractSortName);
        }

        public static SelectedValueWithIdOrKey GetSelectedValueWithIdOrKey(Jurisdiction x)
        {
            if (x is null)
            {
                return new SelectedValueWithIdOrKey();
            }

            return new SelectedValueWithIdOrKey { Id = x.Id, Key = x.Key };
        }

        public static SelectedValueWithKey GetSelectedValueWithKey(Jurisdiction x)
        {
            if (x is null)
            {
                return new SelectedValueWithKey();
            }

            return new SelectedValueWithKey { Key = x.Key };
        }

        protected override DropDownListModel Handle(Request request)
        {
            var selected = request.Selected;
            var dropDownListModel = new DropDownListModel
            {
                SelectedValue = GetItem(selected, request.IncludeOfflineStatus),
                Values = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName()
                    .Where(x => request.ClientSoftwareType is null || x.ClientSoftware == request.ClientSoftwareType)
                    .Select(x => GetItem(x, request.IncludeOfflineStatus))
                    .ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(Jurisdiction selected = null, bool includeOfflineStatus = true, ClientSoftwareType clientSoftwareType = null)
            {
                ClientSoftwareType = clientSoftwareType;
                Selected = selected;
                IncludeOfflineStatus = includeOfflineStatus;
            }

            public ClientSoftwareType ClientSoftwareType { get; }
            public Jurisdiction Selected { get; }
            public bool IncludeOfflineStatus { get; }
        }
    }
}
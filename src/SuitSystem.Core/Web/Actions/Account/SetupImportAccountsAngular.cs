using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class SetupImportAccountsAngular : RequestHandler<SetupImportAccountsAngular.Request, ImportAccountsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupImportAccountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ImportAccountsModel Handle(Request request)
        {
            var result = new ImportAccountsModel
            {
                Jurisdiction = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request()).Result,
                HoldType = _mediator.Send(new GetHoldsDropDownList.Request()).Result,
                Action = new List<KeyValue>
                {
                    new KeyValue("add", "Add", false),
                    new KeyValue("remove_imported", "Remove (imported only)", false),
                    new KeyValue("remove", "Remove", false)
                }
            };
            if (!(request.SelectedJurisdictionKey is null))
            {
                result.Jurisdiction.SelectedValue = result.Jurisdiction.Values.FirstOrDefault(x => x.Key == request.SelectedJurisdictionKey);
            }

            if (!(request.SelectedHoldKey is null))
            {
                result.HoldType.SelectedValue = result.HoldType.Values.FirstOrDefault(x => x.Key == request.SelectedHoldKey);
            }

            result.AccountNumbers = request.AccountNumbers;
            result.GeoNumbers = request.GeoNumbers;
            var selectedAction = request.SelectedAction ?? "add";
            result.Action.ForEach(x => x.Selected = x.Key == selectedAction);

            return result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ImportAccountsModel>
        {
            public Request(
                string selectedJurisdictionKey = null,
                string selectedHoldKey = null,
                string accountNumbers = null,
                string selectedAction = null,
                string geoNumbers = null)
            {
                SelectedJurisdictionKey = selectedJurisdictionKey;
                SelectedHoldKey = selectedHoldKey;
                AccountNumbers = accountNumbers;
                SelectedAction = selectedAction;
                GeoNumbers = geoNumbers;
            }

            public string SelectedJurisdictionKey { get; }
            public string SelectedHoldKey { get; }
            public string AccountNumbers { get; }
            public string SelectedAction { get; }
            public string GeoNumbers { get; set; }
        }
    }
}
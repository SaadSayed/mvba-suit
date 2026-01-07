using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class UpdateAccountTaxesAngular : RequestHandler<UpdateAccountTaxesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateAccountTaxesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert SaveTaxes(List<PropertyAccountTaxRecordCreateUpdateModel> newItems, EnterprisePropertyAccount enterprisePropertyAccount)
        {
            var updateAlert = _mediator.Send(new UpdateTaxesInEnterprisePropertyAccount.Request(newItems, enterprisePropertyAccount)).Result;
            var addAlert = _mediator.Send(new AddTaxesToEnterprisePropertyAccount.Request(newItems, enterprisePropertyAccount)).Result;
            var deleteAlert = _mediator.Send(new DeleteZeroBaseTaxRecordFromEnterprisePropertyAccount.Request(newItems, enterprisePropertyAccount)).Result;

            var message = updateAlert.IsError() ? updateAlert.Text : "";
            message = addAlert.IsError() ? message + " " + addAlert.Text : "";
            message = deleteAlert.IsError() ? message + " " + deleteAlert.Text : "";
            message = message.Trim();
            if (message.Length > 0)
            {
                return Alert.Failure(message);
            }

            return Alert.Success("Taxes were successfully saved.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
            if (enterprisePropertyAccount is null)
            {
                return Alert.GetIdInvalidForTypeAlert<EnterprisePropertyAccount>(request.EnterprisePropertyAccountId);
            }

            var items = new List<PropertyAccountTaxRecordCreateUpdateModel>();
            foreach (var item in request.Items)
            {
                var model = new PropertyAccountTaxRecordCreateUpdateModel(item);
                if (!model.IsValidRequestComponent(out var itemAlert))
                {
                    return itemAlert;
                }
                items.Add(model);
            }

            return SaveTaxes(items, enterprisePropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<PropertyAccountTaxRecordModel> Items { get; set; } = new List<PropertyAccountTaxRecordModel>();
        }
    }
}
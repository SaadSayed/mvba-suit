using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class CreateAccountTaxesAngular : RequestHandler<CreateAccountTaxesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateAccountTaxesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(List<PropertyAccountTaxRecordCreateUpdateModel> newItems, string enterprisePropertyAccountId)
        {
            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(enterprisePropertyAccountId);
            return _mediator.Send(new AddTaxesToEnterprisePropertyAccount.Request(newItems, enterprisePropertyAccount)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var newItems = new List<PropertyAccountTaxRecordCreateUpdateModel>();
            foreach (var item in request.NewItems)
            {
                var newItem = new PropertyAccountTaxRecordCreateUpdateModel(item);
                if (!newItem.IsValidRequestComponent(out var itemAlert))
                {
                    return itemAlert;
                }
                newItems.Add(newItem);
            }

            return Save(newItems, request.EnterprisePropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<PropertyAccountTaxRecordModel> NewItems { get; set; } = new List<PropertyAccountTaxRecordModel>();
        }
    }
}
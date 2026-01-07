using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetDataloadsForJurisdictionListModel : RequestHandler<GetDataloadsForJurisdictionListModel.Request, ReactResponseListModel<ListItem>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadsForJurisdictionListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static ReactResponseListModel<ListItem> Get(Jurisdiction jurisdiction)
        {
            var items = new List<ListItem>();
            if (!(jurisdiction.DataLoadFileName is null))
            {
                items.Add(new ListItem(jurisdiction.DataLoadFileName, jurisdiction.DataloadName));
            }

            if (!(jurisdiction.OneOffDataLoadFileName is null))
            {
                items.Add(new ListItem(jurisdiction.OneOffDataLoadFileName, jurisdiction.OneOffDataloadName));
            }

            return new ReactResponseListModel<ListItem>(items, Alert.Empty());
        }

        protected override ReactResponseListModel<ListItem> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<ListItem>(null, alert);
            }

            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.JurisdictionKey); // checked

            return Get(jurisdiction);
        }

        [ExportTsInterface, TsIgnoreBase, System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<ListItem>>
        {
            public Request(string jurisdictionKey)
            {
                JurisdictionKey = jurisdictionKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
        }
    }
}
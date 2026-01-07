using System;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSubjurisdictionsForJurisdictionListModel : RequestHandler<GetSubjurisdictionsForJurisdictionListModel.Request, ReactResponseListModel<ReactSubjurisdictionListModel>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetSubjurisdictionsForJurisdictionListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<ReactSubjurisdictionListModel> Get(Jurisdiction jurisdiction)
        {
            var subjurisdictions = jurisdiction.Subjurisdictions.OrderBy(x=>x.DisplayOrderNumber).ToList();
            var converted = subjurisdictions.Select(GetItem).ToList();

            return new ReactResponseListModel<ReactSubjurisdictionListModel>(converted, Alert.Empty());
        }

        private static ReactSubjurisdictionListModel GetItem(Subjurisdiction x)
        {
            return new ReactSubjurisdictionListModel
            {
                Active = x.Active,
                SubjurisdictionCode = x.SubjurisdictionCode,
                DisplayName = GetSubjurisdictionsForJurisdictionReactListItemArray.GetDisplayName(x),
                DisplayOrderNumber = x.DisplayOrderNumber,
                Id = x.Key,
                IsClient = x.IsClient,
                IsSelectForProcessing = x.IsSelectForProcessing
            };
        }

        protected override ReactResponseListModel<ReactSubjurisdictionListModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<ReactSubjurisdictionListModel>(null, alert);
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.JurisdictionIdOrKey); // checked
            return Get(jurisdiction);
        }

        [ExportTsInterface]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<ReactSubjurisdictionListModel>>
        {
            public Request(string jurisdictionIdOrKey)
            {
                JurisdictionIdOrKey = jurisdictionIdOrKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey)]
            public string JurisdictionIdOrKey { get; }
        }
    }
}
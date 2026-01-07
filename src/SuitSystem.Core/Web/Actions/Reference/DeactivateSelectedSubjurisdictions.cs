using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeactivateSelectedSubjurisdictions : RequestHandler<DeactivateSelectedSubjurisdictions.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeactivateSelectedSubjurisdictions(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Deactivate(string jurisdictionKey, List<Subjurisdiction> subjurisdictions)
        {
            var errors = new List<string>();
            foreach (var subjurisdiction in subjurisdictions)
            {
                subjurisdiction.Active = false;
                var saveAlert = _mediator.SaveToSqlServer(subjurisdiction);
                if (!saveAlert.IsSuccess())
                {
                    errors.Add(saveAlert.Text);
                }
            }

            _mediator.Send(new ReorderSubjurisdictionDisplayOrderNumbers.Request(jurisdictionKey));

            var alert = errors.Any() ? Alert.Failure(errors.CombineAsEnglishSentence()) : Alert.Success("Selected subjurisdiction(s) have been deactivated");
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var subjurisdictions = new List<Subjurisdiction>();
            foreach (var subjurisdictionIdOrKey in request.ItemIds)
            {
                var (subjurisdiction, _) = _mediator.TryGetSubjurisdictionOrAlert(subjurisdictionIdOrKey); // checked

                subjurisdictions.Add(subjurisdiction);
            }

            return Deactivate(request.Key, subjurisdictions);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Subjurisdiction), FieldValidationType.DomainTypeId)]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string Key { get; set; } = "";
        }
    }
}
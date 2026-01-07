using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetJurisdictionReact : RequestHandler<GetJurisdictionReact.Request, ReactResponseModel<JurisdictionReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private JurisdictionReactModel Get(Jurisdiction jurisdiction)
        {
            var model = _mediator.Send(new ConvertToJurisdictionReactModel.Request(jurisdiction)).Result;
            return model;
        }

        protected override ReactResponseModel<JurisdictionReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<JurisdictionReactModel>
                {
                    Alert = alert
                };
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Id); // checked
            return new ReactResponseModel<JurisdictionReactModel>(Get(jurisdiction), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<JurisdictionReactModel>>
        {
            public Request(string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey), ValidationReplaceEmptyStringWithNull]
            public string Id { get; }
        }
    }
}
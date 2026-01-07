using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class MarkMultipleCommonClaimsAgentsAsInactiveByIdReact : RequestHandler<MarkMultipleCommonClaimsAgentsAsInactiveByIdReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkMultipleCommonClaimsAgentsAsInactiveByIdReact(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert MarkInactive(ICollection<string> agentIds)
        {
            foreach (var id in agentIds)
            {
                var agent = _mediator.GetCommonClaimsAgent(id); // checked
                agent.Inactive = true;
                _ravenDbSaveService.Save(agent);
            }
            return Alert.Success("Common Claims Agent" + (agentIds.Count == 1 ? "" : "s")+ " marked inactive.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return MarkInactive(request.ItemIds);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveListOfIds
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(FieldValidationType.CommonClaimsAgent), ValidationFieldLabel("Common Claims Agent")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListDomainEntityComments : RequestHandler<ListDomainEntityComments.Request, ReactResponseListModel<DomainEntityCommentReactModel>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListDomainEntityComments(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private IEnumerable<DomainEntityCommentReactModel> GetList(string domainId)
        {
            List<RavenDomainEntityComment> ravenEntityComments;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenDomainEntityComment, DomainEntityCommentSearchIndex>(session)
                    .Where(x=>x.DomainId == domainId);
                ravenEntityComments = session.GetAllFrom(query)
                    .ToList();
            }

            var userCache = _mediator.CreateUserCache();

            return ravenEntityComments
                .Select(x=>_mediator.Send(new ConvertToDomainEntityCommentReactModel.Request(x, userCache)).Result)
                .ToList();
        }

        protected override ReactResponseListModel<DomainEntityCommentReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<DomainEntityCommentReactModel>(null, alert);
            }

            if (request.DomainId.Trim().Length == 0)
            {
                return new ReactResponseListModel<DomainEntityCommentReactModel>(null, Alert.Failure("DomainId is empty."));
            }
            var items = GetList(request.DomainId).ToList();
            return new ReactResponseListModel<DomainEntityCommentReactModel>(items, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<DomainEntityCommentReactModel>>
        {
            public Request([NotNull] string domainId)
            {
                DomainId = domainId;
            }

            [TsNotNull, ValidationRequireNonEmpty, NotNull]
            public string DomainId { get; }
        }
    }
}
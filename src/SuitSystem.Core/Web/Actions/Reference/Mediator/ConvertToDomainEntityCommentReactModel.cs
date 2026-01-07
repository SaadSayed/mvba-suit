using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToDomainEntityCommentReactModel : RequestHandler<ConvertToDomainEntityCommentReactModel.Request, DomainEntityCommentReactModel>
    {
        private DomainEntityCommentReactModel Convert(RavenDomainEntityComment comment, UserCache userCache)
        {
            var model = new DomainEntityCommentReactModel();
            model.Id = comment.ControlNumber;
            model.CreatedBy = new KeyAndDescriptionReactModel(userCache.Get(comment.CreatedBy));
            model.CreatedDate = comment.CreateDate.ToIso8601String();
            model.ClientContext = comment.ClientContext.Select(x => new KeyAndDescriptionReactModel(x)).ToList();
            model.DeletedBy = comment.DeletedBy is null ? null : new KeyAndDescriptionReactModel(userCache.Get(comment.DeletedBy));
            model.DeletedDate = comment.DeletedDate is null ? null : comment.DeletedDate.ToIso8601String();
            model.DomainId = comment.DomainId;
            model.Status = comment.Status;
            model.Text = comment.Text;
            model.Type = comment.Type;
            model.UpdatedBy = comment.UpdatedBy is null ? null : new KeyAndDescriptionReactModel(userCache.Get(comment.UpdatedBy));
            model.UpdatedDate = comment.UpdatedDate is null ? null : comment.UpdatedDate.ToIso8601String();
            model.UpdateId = comment.UpdateId;
            model.Version = comment.Version;
            return model;
        }

        protected override DomainEntityCommentReactModel Handle(Request request)
        {
            return Convert(request.Source, request.UserCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DomainEntityCommentReactModel>
        {
            public Request([NotNull] RavenDomainEntityComment source, [NotNull] UserCache userCache)
            {
                Source = source;
                UserCache = userCache;
            }

            [NotNull]
            public RavenDomainEntityComment Source { get; }
            [NotNull]
            public UserCache UserCache { get; }
        }
    }
}
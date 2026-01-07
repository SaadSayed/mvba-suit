using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToReferenceFileReactModel : RequestHandler<ConvertToReferenceFileReactModel.Request, ReferenceFileReactModel>
    {
        // ReSharper disable once SuggestBaseTypeForParameter
        private static ReferenceFileReactModel ConvertToModel(CommonDefendantFile commonDefendantFile)
        {
            var model = new ReferenceFileReactModel
            {
                FileName = commonDefendantFile.FileName,
                Description = commonDefendantFile.Description,
                LastUpdatedAt = commonDefendantFile.CreateDate.ToIso8601String(),
                LastUpdatedBy = new KeyAndDescriptionReactModel(commonDefendantFile.CreatedBy, false),
                Id = commonDefendantFile.Id.ToString()
            };
            if (commonDefendantFile.UpdateDate.HasValue)
            {
                model.LastUpdatedAt = commonDefendantFile.UpdateDate.ToIso8601String();
                model.LastUpdatedBy = new KeyAndDescriptionReactModel(commonDefendantFile.UpdatedBy);
            }

            return model;
        }

        protected override ReferenceFileReactModel Handle(Request request)
        {
            return ConvertToModel(request.CommonDefendantFile);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReferenceFileReactModel>
        {
            public Request([NotNull] CommonDefendantFile commonDefendantFile)
            {
                CommonDefendantFile = commonDefendantFile;
            }

            public CommonDefendantFile CommonDefendantFile { get; }
        }
    }
}
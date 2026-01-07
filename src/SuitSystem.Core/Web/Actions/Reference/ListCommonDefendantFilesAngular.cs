using System.Globalization;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCommonDefendantFilesAngular : RequestHandler<ListCommonDefendantFilesAngular.Request, EntityFileListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCommonDefendantFilesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EntityFileListModel Get(CommonDefendant commonDefendant)
        {

            return new EntityFileListModel
            {
                EntityId = commonDefendant.Id,
                AddNew = new AddNewFileModel
                {
                    Id = commonDefendant.Id
                },
                Files = commonDefendant.CommonDefendantFiles
                    .OrderByDescending(x=>x.CreateDate)
                    .Select(x => GetEntityFileModel(x, commonDefendant))
                    .ToList()
            };
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private EntityFileModel GetEntityFileModel(CommonDefendantFile x, CommonDefendant source)
        {
            var fileName = Path.GetFileNameWithoutExtension(x.FileName);
            var model = new EntityFileModel
            {
                Id = x.Id,
                FileName = x.FileName,
                IsPublic = x.IsPublic,
                Url = _mediator.Send(new GetEntityFile.Request(source.Id.ToString(), x.Id.ToString(), Core.Constants.FilePaths.UploadCommonDefendantDocumentsDirectory, fileName)).Result,
                Description = x.Description,
                CreateDate = x.CreateDate.ToString("g", CultureInfo.CurrentCulture),
                CreatedBy = x.CreatedBy.DisplayName,
                EntityId = source.Id.ToString(),
                EntityType = nameof(CommonDefendant)
            };
            if (x.UpdateDate.HasValue)
            {
                model.UpdateDate = x.UpdateDate.Value.ToString("g", CultureInfo.CurrentCulture);
                model.UpdatedBy = x.UpdatedBy?.DisplayName ?? "Unknown";
            }

            return model;
        }

        protected override EntityFileListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EntityFileListModel
                {
                    Alert = alert
                };
            }

            var commonDefendant = _mediator.GetCommonDefendant(request.CommonDefendantId); // checked

            return Get(commonDefendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityFileListModel>
        {
            public Request([NotNull] string commonDefendantId)
            {
                CommonDefendantId = commonDefendantId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendant))]
            public string CommonDefendantId { get; }
        }
    }
}
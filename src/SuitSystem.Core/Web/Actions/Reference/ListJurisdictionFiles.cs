using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListJurisdictionFiles : RequestHandler<ListJurisdictionFiles.Request, EntityFileListModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ListJurisdictionFiles(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private EntityFileListModel List(Jurisdiction jurisdiction)
        {
            List<RavenJurisdictionFile> jurisdictionFiles;

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                jurisdictionFiles = _ravenDbRepository.Query<RavenJurisdictionFile>(session).Where(x => x.JurisdictionKey == jurisdiction.JurisdictionCode).ToList();
            }

            var userCache = _mediator.CreateUserCache();

            var model = new EntityFileListModel
            {
                EntityKey = jurisdiction.Key,
                AddNew = new AddNewFileModel
                {
                    Id = jurisdiction.Id,
                    Key = jurisdiction.Key
                },
                Files = jurisdictionFiles.Select(x => GetEntityFileModel(x, userCache, jurisdiction)).ToList()
            };
            return model;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private EntityFileModel GetEntityFileModel(RavenJurisdictionFile x, UserCache userCache, Jurisdiction source)
        {
            var fileName = Path.GetFileNameWithoutExtension(x.FileName);
            var createdBy = userCache.Get(x.CreatedBy);
            var file = new EntityFileModel
            {
                Key = x.FileId,
                FileName = x.FileName,
                IsPublic = x.IsPublic,
                Url = _mediator.Send(new GetEntityFile.Request(source.Key, x.FileId, Core.Constants.FilePaths.UploadJurisdictionDocumentsDirectory, fileName)).Result,
                Description = x.Description,
                CreateDate = x.CreateDate.ToString("g", CultureInfo.CurrentCulture),
                CreatedBy = createdBy.DisplayName,
                EntityId = source.Key,
                EntityType = nameof(Jurisdiction)
            };
            if (x.UpdateDate.HasValue)
            {
                var updatedBy = userCache.Get(x.CreatedBy);
                file.UpdateDate = x.UpdateDate.Value.ToString("g", CultureInfo.CurrentCulture);
                file.UpdatedBy = updatedBy.DisplayName;
            }

            return file;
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
            var jurisdiction = _mediator.GetJurisdiction(request.JurisdictionKey);
            return List(jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityFileListModel>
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
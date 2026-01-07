using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ShowSuitCaseFilesAngular : RequestHandler<ShowSuitCaseFilesAngular.Request, FileUploadAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ShowSuitCaseFilesAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        public static IEnumerable<FileDetail> Sort(IEnumerable<FileDetail> files, [CanBeNull] FilesSortByOptions sortBy, bool requestOrderByDescending=false)
        {
            if (sortBy == FilesSortByOptions.Name)
            {
                return requestOrderByDescending
                    ? files.OrderByDescending(x => x.name)
                    : files.OrderBy(x => x.name);
            }

            if (sortBy == FilesSortByOptions.LastUpdatedBy)
            {
                return requestOrderByDescending
                    ? files.OrderByDescending(x => x.createdBy)
                    : files.OrderBy(x => x.createdBy);
            }

            if (sortBy == FilesSortByOptions.LastUpdatedAt)
            {
                return requestOrderByDescending
                    ? files.OrderByDescending(x => x.updateDate)
                    : files.OrderBy(x => x.updateDate);
            }

            if (sortBy == FilesSortByOptions.FileType)
            {
                return requestOrderByDescending
                    ? files.OrderByDescending(x => x.fileType)
                    : files.OrderBy(x => x.fileType);
            }

            return requestOrderByDescending
                ? files.OrderByDescending(x => x.createDateTime.Ticks)
                : files.OrderBy(x => x.createDateTime.Ticks);
        }

        private FileUploadAngularModel Edit(Case @case, [CanBeNull] FilesSortByOptions sortBy, bool requestOrderByDescending)
        {
            var files = _mediator.Send(new GetUploadedFileDetails.Request(FileUploadCaseType.SuitCase, @case.DateCreated, @case.ControlNumber, @case.Id)).Result;
            var userPermissions = _mediator.CurrentUserPermissions();
            var fileTypes = FileUploadCaseType.SuitCase.GetFileTypes(_mediator)
                .Select(x =>
                {
                    var fileId = int.Parse(x.Key);
                    return new KeyValue(fileId, x.Description);
                })
                .ToList();
            var userCache = _mediator.CreateUserCache();
            var model = new FileUploadAngularModel
            {
                Id = @case.Id,
                EntityType = FileUploadCaseType.SuitCase.Key,
                Details = @case.GetCaseDetails(),
                FileType = new DropDownListModel
                {
                    Values = fileTypes
                },
                Files = Sort(files, sortBy, requestOrderByDescending)
                    .Select(x => GetFileModel2(x, fileTypes, userCache))
                    .ToList(),
                AddNew = new AddNewFileModel
                {
                    Id = @case.Id,
                    EntityType = FileUploadCaseType.SuitCase.Key
                },
                PermissionToDeleteUploadedFiles = userPermissions.ToDeleteUploadedFiles
            };

            var validations = _validationService.For<AddNewFileModel, AddNewFileModel>().GetValidations(model.AddNew);
            model.AddNew.Validation = new ValidationModel(validations);

            return model;
        }

        private static FileAngularModel GetFileModel2(FileDetail x, List<KeyValue> fileTypes, UserCache userCache)
        {
            var updatedBy = userCache.TryGet(x.createdBy);
            return new FileAngularModel
            {
                Name = x.name,
                FileDescription = x.nameWithoutExtension,
                FileTypeSelectedValue = fileTypes.FirstOrDefault(y => y.Value == x.fileType),
                Url = x.url,
                Edit = false,
                LastUpdatedAt = x.createDate,
                LastUpdatedBy = new KeyAndDescriptionReactModel(updatedBy, false).Description, // handles unknown
                FileType = x.fileType,
                Stamped = x.stamped
            };
        }

        protected override FileUploadAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new FileUploadAngularModel
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked
            var sortBy = FilesSortByOptions.GetFor(request.SortBy); // checked

            return Edit(@case, sortBy, request.OrderByDescending);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FileUploadAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string Id { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(FilesSortByOptions))]
            public string SortBy { get; set; } = nameof(FileAngularModel.LastUpdatedAt);
            public bool OrderByDescending { get; set; } = true;
        }
    }
}
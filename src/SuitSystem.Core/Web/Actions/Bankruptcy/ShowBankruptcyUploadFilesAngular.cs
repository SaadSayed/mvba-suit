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
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ShowBankruptcyUploadFilesAngular : RequestHandler<ShowBankruptcyUploadFilesAngular.Request, FileUploadAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ShowBankruptcyUploadFilesAngular(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private FileUploadAngularModel Edit(BankruptcyCase bankruptcyCase, [CanBeNull] FilesSortByOptions sortBy, bool requestOrderByDescending)
        {
            // ReSharper disable once PossibleInvalidOperationException
            var files = _mediator.Send(new GetUploadedFileDetails.Request(FileUploadCaseType.BankruptcyCase, bankruptcyCase.CreateDate, bankruptcyCase.Id.ToString(), bankruptcyCase.Id)).Result;
            var userPermissions = _mediator.CurrentUserPermissions();
            var fileTypes = FileUploadCaseType.BankruptcyCase.GetFileTypes(_mediator)
                .Select(x =>
                {
                    var fileId = int.Parse(x.Key);
                    return new KeyValue(fileId, x.Description);
                })
                .ToList();
            var userCache = _mediator.CreateUserCache();
            var model = new FileUploadAngularModel
            {
                Id = bankruptcyCase.Id,
                EntityType = FileUploadCaseType.BankruptcyCase.Key,
                Details = bankruptcyCase.GetCaseDetails(),
                FileType = new DropDownListModel
                {
                    Values = fileTypes
                },
                Files = ShowSuitCaseFilesAngular.Sort(files, sortBy, requestOrderByDescending)
                    .Select(x => GetModel(x, fileTypes, userCache))
                    .ToList(),
                AddNew = new AddNewFileModel
                {
                    Id = bankruptcyCase.Id,
                    EntityType = FileUploadCaseType.BankruptcyCase.Key
                },
                PermissionToDeleteUploadedFiles = userPermissions.ToDeleteUploadedFiles
            };

            var validations = _validationService.For<AddNewFileModel, AddNewFileModel>().GetValidations(model.AddNew);
            model.AddNew.Validation = new ValidationModel(validations);

            return model;
        }

        private static FileAngularModel GetModel(FileDetail x, List<KeyValue> fileTypes, UserCache userCache)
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
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked

            var sortBy = FilesSortByOptions.GetFor(request.SortBy);
            return Edit(bankruptcyCase, sortBy, request.OrderByDescending);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FileUploadAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(FilesSortByOptions))]
            public string SortBy { get; set; }
            public bool OrderByDescending { get; set; }
        }
    }
}
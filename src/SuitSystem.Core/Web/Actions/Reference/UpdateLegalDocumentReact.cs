using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateLegalDocumentReact : RequestHandler<UpdateLegalDocumentReact.Request, ReactResponseModel<LegalDocumentReactModel>>
    {
        public static readonly string InactiveLegalDocumentsCannotBeChanged = "Inactive Legal Documents cannot be changed.";
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateLegalDocumentReact(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private ReactResponseModel<LegalDocumentReactModel> Update(LegalDocument legalDocument, IHavePopulateLegalDocumentFieldsReact request)
        {
            if (legalDocument.Inactive)
            {
                return new ReactResponseModel<LegalDocumentReactModel>
                {
                    Alert = Alert.Failure(InactiveLegalDocumentsCannotBeChanged)
                };
            }

            if (!string.IsNullOrEmpty(legalDocument.BaseFileName) && legalDocument.BaseFileName != request.BaseFileName)
            {
                // changed BaseFileName

                var newLegalDocument = legalDocument.MapTo<LegalDocument>(x => x.Id);

                var populateAlert = _mediator.Send(new PopulateLegalDocumentReact.Request(request, newLegalDocument)).Result;
                if (!populateAlert.IsSuccess())
                {
                    return new ReactResponseModel<LegalDocumentReactModel>(null, populateAlert);
                }

                var matches = _mediator.GetAllLegalDocuments()
                    .Where(x => x.Name == newLegalDocument.Name)
                    .Where(x => x.BaseFileName == newLegalDocument.BaseFileName)
                    .Where(x => x.FilingType == newLegalDocument.FilingType)
                    .Where(x => !x.Inactive)
                    .ToList();
                if (matches.Count > 0)
                {
                    // changed BaseFileName results in an active duplicate

                    var error = _mediator.SaveToSqlServer(newLegalDocument); // this will fail with validation error
                    return new ReactResponseModel<LegalDocumentReactModel>(null, error.BuildAlert<LegalDocument>(Operation.Save));
                }

                // no duplicates
                var alert = _mediator.SaveToSqlServer(newLegalDocument);
                if (!alert.IsSuccess())
                {
                    // unexpectedly failed
                    return new ReactResponseModel<LegalDocumentReactModel>(null, alert.BuildAlert<LegalDocument>(Operation.Save));
                }

                legalDocument.Inactive = true;
                _repository.Save(legalDocument);
                var newModel = _mediator.Send(new ConvertToLegalDocumentReactModel.Request(newLegalDocument)).Result;
                return new ReactResponseModel<LegalDocumentReactModel>(newModel, alert.BuildAlert<LegalDocument>(Operation.Save));
            }
            else
            {
                // did not change BaseFileName
                var populateAlert = _mediator.Send(new PopulateLegalDocumentReact.Request(request, legalDocument)).Result;
                if (!populateAlert.IsSuccess())
                {
                    return new ReactResponseModel<LegalDocumentReactModel>(null, populateAlert);
                }

                var updateNotification = _mediator.SaveToSqlServer(legalDocument);

                var alert = updateNotification.BuildAlert<LegalDocument>(Operation.Save);
                var model = _mediator.Send(new ConvertToLegalDocumentReactModel.Request(legalDocument)).Result;
                return new ReactResponseModel<LegalDocumentReactModel>(model, alert);
            }
        }

        protected override ReactResponseModel<LegalDocumentReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<LegalDocumentReactModel>(null, alert);
            }

            var legalDocument = _mediator.GetLegalDocument(request.Id); // checked

            return Update(legalDocument, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<LegalDocumentReactModel>>, IHavePopulateLegalDocumentFieldsReact
        {
            [TsNotNull, NotNull, ValidationType(typeof(LegalDocument), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string DocumentTypeKey { get; set; } = "";
            [TsNotNull]
            public string BaseFileName { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            public bool IsSuitCaseType { get; set; }
            public bool IsTaxWarrantCaseType { get; set; }
            public bool IsBankruptcyCaseType { get; set; }
            public bool IsInitialFiling { get; set; }
            public bool IsSubsequentFiling { get; set; }
        }
    }
}
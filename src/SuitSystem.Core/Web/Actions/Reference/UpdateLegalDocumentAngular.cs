using System.Collections.Generic;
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
    public sealed class UpdateLegalDocumentAngular : RequestHandler<UpdateLegalDocumentAngular.Request, AngularResponseModel<LegalDocumentAngularModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateLegalDocumentAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private AngularResponseModel<LegalDocumentAngularModel> Update(LegalDocument legalDocument, IHavePopulateLegalDocumentFieldsAngular request)
        {
            if (legalDocument.Inactive)
            {
                return new AngularResponseModel<LegalDocumentAngularModel>
                {
                    Alert = Alert.Failure("Inactive Legal Documents cannot be changed.")
                };
            }

            if (!string.IsNullOrEmpty(legalDocument.BaseFileName) && legalDocument.BaseFileName != request.BaseFileName)
            {
                // changed BaseFileName

                var newLegalDocument = legalDocument.MapTo<LegalDocument>(x => x.Id);

                var populateAlert = _mediator.Send(new PopulateLegalDocumentAngular.Request(request, newLegalDocument)).Result;
                if (!populateAlert.IsSuccess())
                {
                    return new AngularResponseModel<LegalDocumentAngularModel>(null, populateAlert);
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
                    return new AngularResponseModel<LegalDocumentAngularModel>(null, error.BuildAlert<LegalDocument>(Operation.Save));
                }

                // no duplicates
                var alert = _mediator.SaveToSqlServer(newLegalDocument);
                if (alert.IsSuccess())
                {
                    legalDocument.Inactive = true;
                    _repository.Save(legalDocument);
                    var newModel = _mediator.Send(new ConvertToLegalDocumentAngularModel.Request(newLegalDocument)).Result;
                    return new AngularResponseModel<LegalDocumentAngularModel>(newModel, alert.BuildAlert<LegalDocument>(Operation.Save));
                }

                // unexpectedly failed
                return new AngularResponseModel<LegalDocumentAngularModel>(null, alert.BuildAlert<LegalDocument>(Operation.Save));
            }
            else
            {
                // did not change BaseFileName
                var populateAlert = _mediator.Send(new PopulateLegalDocumentAngular.Request(request, legalDocument)).Result;
                if (!populateAlert.IsSuccess())
                {
                    return new AngularResponseModel<LegalDocumentAngularModel>(null, populateAlert);
                }

                var updateNotification = _mediator.SaveToSqlServer(legalDocument);

                var alert = updateNotification.BuildAlert<LegalDocument>(Operation.Save);
                var model = _mediator.Send(new ConvertToLegalDocumentAngularModel.Request(legalDocument)).Result;
                return new AngularResponseModel<LegalDocumentAngularModel>(model, alert);
            }
        }

        protected override AngularResponseModel<LegalDocumentAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<LegalDocumentAngularModel>(null, alert);
            }

            var legalDocument = _mediator.GetLegalDocument(request.Id); // checked

            return Update(legalDocument, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<LegalDocumentAngularModel>>, IHavePopulateLegalDocumentFieldsAngular
        {
            [TsNotNull, NotNull, ValidationType(typeof(LegalDocument))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string DocumentTypeKey { get; set; } = "";
            [TsNotNull]
            public IList<string> SelectedFilingTypeKeys { get; set; } = new List<string>();
            [TsNotNull]
            public string BaseFileName { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            public bool IsSuitCaseType { get; set; }
            public bool IsTaxWarrantCaseType { get; set; }
            public bool IsBankruptcyCaseType { get; set; }
        }
    }
}
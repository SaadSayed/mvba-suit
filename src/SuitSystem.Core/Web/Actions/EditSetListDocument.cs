using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class EditSetListDocument : RequestHandler<EditSetListDocument.Request, SetListDocumentGenerationModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public EditSetListDocument(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private SetListDocumentGenerationModel Edit(Setting setting, Request request)
        {
            var orderedCases = new List<Case>();
            if (!(request.SelectedItems is null) && request.SelectedItems.Any())
            {
                foreach (var id in request.SelectedItems)
                {
                    var @case = _mediator.GetSuitCase(id); // checked
                    orderedCases.Add(@case);
                }
            }
            else
            {
                orderedCases.AddRange(setting.GetOrderedCases());
            }

            var documentTypes = request.DocumentTypes.Select(DocumentType.GetFor).ToList(); // checked

            var documentGenerationModel = _mediator.Send(new GetDocumentGenerationModel.Request(request.EntityType, documentTypes, request.DocumentCategory, request.EntityId)).Result;
            if (!documentGenerationModel.Alert.IsSuccess())
            {
                return new SetListDocumentGenerationModel
                {
                    Alert = documentGenerationModel.Alert
                };
            }
            var model = new SetListDocumentGenerationModel
            {
                DocumentGeneration = documentGenerationModel,
                HasOptionToIncludeAccountNumbers = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedIncludeAccountNumbers>(documentTypes),
                SettingDate = setting.SettingDate.DisplayAs_9_23_1976(),
                SettingTime = setting.SettingTime.GetDisplayTime(),
                HasSetList = true,
                County = setting.County.Name,
                Court = setting.SettingLocationType == SettingLocationType.IndividualCourt ? setting.Court.ToNonNull().GetCourtDescription() : setting.OtherLocation,
                HasOrderedCases = true,
                OrderedCases = orderedCases
                    .Select(x =>
                    {
                        var judgmentStatus = x.JudgmentType.OrDefault().TemplateDescription;
                        var @case = new SettingCase2
                        {
                            Id = x.Id,
                            CaseDetails = $"{x.GetCaseNumber()}: {x.Styling}",
                            NonMvbaClients = _mediator.Send(new GetPartiesForSetting.Request(x)).Result.Join("\n"),
                            CitationByPostingOrPublication = _mediator.Send(new GetLastCitationIfByPostingOrPublication.Request(x)).Result,
                            Answers = x.DefendantAnswers.Join("\n"),
                            JudgmentStatus = x.JudgmentType == JudgmentType.CourtCostsJudgment ? $"{judgmentStatus} {(_mediator.Send(new GetSuitCaseCourtCosts.Request(x)).Result?.Amount ?? 0).FormatAsDollarValue()}" : judgmentStatus
                        };
                        return @case;
                    })
                    .ToList()
            };
            var validations = _validationService.For<NoticeOfTrialDocumentGenerationModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        protected override SetListDocumentGenerationModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SetListDocumentGenerationModel
                {
                    Alert = alert
                };
            }

            var setting = _mediator.GetSetting(request.EntityId); // checked

            return Edit(setting, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SetListDocumentGenerationModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Setting))]
            public string EntityId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(DocumentSelectionType))]
            public string EntityType { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(DocumentType)), ValidationFieldLabel("Document Type")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> DocumentTypes { get; set; } = new List<string>();
            [TsNull, CanBeNull, ValidationType(typeof(Case)), ValidationFieldLabel("Case")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SelectedItems { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(DocumentCategory))]
            public string DocumentCategory { get; set; } = "";
        }
    }
}
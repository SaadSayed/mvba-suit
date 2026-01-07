using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.Common;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GenerateBankruptcyDocumentReact : RequestHandler<GenerateBankruptcyDocumentReact.Request, ReactResponseListModel<DocumentTypeGenerationResultReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateBankruptcyDocumentReact(
            IMediator mediator,
            ITemplateDataMapper templateDataMapper)
        {
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private ReactResponseListModel<DocumentTypeGenerationResultReactModel> Generate(Request request)
        {
            var (bankruptcyCase, bankruptcyCaseAlert) = _mediator.TryGetBankruptcyCaseOrAlert(request.DocumentGeneration.EntityId);
            if (bankruptcyCase is null)
            {
                return new ReactResponseListModel<DocumentTypeGenerationResultReactModel>
                {
                    Alert = bankruptcyCaseAlert
                };
            }

            var (documentsModel, documentsModelAlert) = Convert(request);
            if (documentsModel is null)
            {
                return new ReactResponseListModel<DocumentTypeGenerationResultReactModel>
                {
                    Alert = documentsModelAlert
                };
            }

            var templateData = _mediator.Send(new GetTemplateData.Request(null, null, bankruptcyCase)).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            _templateDataMapper.Map(documentsModel, templateData, templateAggregateListContainer);
            var documentGenerationStepResults = _mediator.Send(new GenerateDocumentsForBankruptcy.Request(bankruptcyCase, templateData, templateAggregateListContainer)).Result;
            var model = new ReactResponseListModel<DocumentTypeGenerationResultReactModel>
            {
                Items = documentGenerationStepResults
                    .Select(x =>
                    {
                        var result = new DocumentTypeGenerationResultReactModel
                        {
                            DocumentType = new KeyAndDescriptionReactModel(x.DocumentType),
                            Alert = x.Result.ToAlert("Success")
                        };
                        if (!(x.Claimant is null))
                        {
                            result.Entity = new KeyAndDescriptionReactModel(x.Claimant);
                        }

                        return result;
                    })
                    .ToList(),
                Alert = Alert.Success("")
            };
            return model;
        }

        private Tuple<BankruptcyDocumentsModel,Alert> Convert(Request request)
        {
            // ReSharper disable UseObjectOrCollectionInitializer
            var model = new BankruptcyDocumentsModel();
            if (!string.IsNullOrEmpty(request.SigningAttorney))
            {
                var signingAttorney = _mediator.GetAttorney(request.SigningAttorney); // checked
                model.SigningAttorney = signingAttorney.Id;
            }

            model.CheckNumber = request.CheckNumber;
            model.CheckAmount = request.CheckAmount;
            model.TaxYears = request.TaxYears;
            model.DocumentTypes = request.DocumentGeneration.DocumentTypes.Join("/"); // document type is string document description ?
            model.TaxCalculationMonth = request.TaxCalculationMonth.TryGetMonth(); // checked

            if (!string.IsNullOrEmpty(request.TaxCalculationYear))
            {
                model.TaxCalculationYear = request.TaxCalculationYear.GetYear(); // checked
            }
            
            model.PlanTitle = request.PlanTitle;
            model.ClaimClass = request.ClaimClass;
            model.IsAmendedProofOfClaim = request.IsAmendedProofOfClaim;
            model.IncludeAdequateProtectionLanguage = request.IncludeAdequateProtectionLanguage;
            model.DocumentSelectorModel = new DocumentSelectorModel
            {
                DocumentTypes = request.DocumentGeneration.DocumentTypes, // string document description?
                DocumentCategory = request.DocumentGeneration.DocumentCategory,
                Id = request.DocumentGeneration.EntityId
            };

            if (!string.IsNullOrEmpty(request.SignDate))
            {
                var (signDate, signDateAlert) = request.SignDate.TryGetDateOrAlert("Sign Date");
                if (signDate is null)
                {
                    return new Tuple<BankruptcyDocumentsModel, Alert>(null, signDateAlert);
                }
                model.SignDate = signDate;
            }

            model.SelectedClaimantIds = new List<int>();
            foreach (var id in request.Claimants)
            {
                var (claimant, claimantAlert) = _mediator.TryGetClaimantOrAlert(id);
                if (claimant is null)
                {
                    return new Tuple<BankruptcyDocumentsModel, Alert>(null, claimantAlert);
                }
                model.SelectedClaimantIds.Add(claimant.Id);
            }

            var claimantIdsOrderedByDisplayOrderNumber = model.SelectedClaimantIds
                .Select(x => _mediator.GetClaimant(x))
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => x.Id)
                .ToList();
            model.SelectedClaimantIds = claimantIdsOrderedByDisplayOrderNumber;

            if (!(request.PotentialClaimants is null))
            {
                model.SelectedPotentialClaimantIds = new List<int>();
                foreach (var id in request.PotentialClaimants)
                {
                    var (claimant, claimantAlert) = _mediator.TryGetClaimantOrAlert(id);
                    if (claimant is null)
                    {
                        return new Tuple<BankruptcyDocumentsModel, Alert>(null, claimantAlert);
                    }
                    model.SelectedPotentialClaimantIds.Add(claimant.Id);
                }

                var potentialClaimantIdsOrderedByDisplayOrderNumber = model.SelectedPotentialClaimantIds
                    .Select(x => _mediator.GetClaimant(x))
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(x => x.Id)
                    .ToList();
                model.SelectedPotentialClaimantIds = potentialClaimantIdsOrderedByDisplayOrderNumber;
            }

            model.SelectedClaimantTracts = new List<int>();
            foreach (var id in request.ClaimantTracts.Distinct())
            {
                var (tract, alert) = _mediator.TryGetBankruptcyTractOrAlert(id); // not checked
                if (tract is null)
                {
                    return new Tuple<BankruptcyDocumentsModel, Alert>(null, alert);
                }
                model.SelectedClaimantTracts.Add(tract.Id);
            }
            return new Tuple<BankruptcyDocumentsModel, Alert>(model, null);
        }

        protected override ReactResponseListModel<DocumentTypeGenerationResultReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<DocumentTypeGenerationResultReactModel>
                {
                    Alert = alert
                };
            }

            if (!request.DocumentGeneration.IsValidRequestComponent(out var validationAlert))
            {
                return new ReactResponseListModel<DocumentTypeGenerationResultReactModel>
                {
                    Alert = validationAlert
                };
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<DocumentTypeGenerationResultReactModel>>
        {
            [TsNotNull, NotNull]
            public DocumentGenerationRequestComponentModel DocumentGeneration { get; set; } = new DocumentGenerationRequestComponentModel();
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string SignDate { get; set; }
            [TsNull, CanBeNull]
            public string TaxYears { get; set; }
            [TsNull, CanBeNull]
            public string CheckNumber { get; set; }
            [TsNull, CanBeNull]
            public string ClaimClass { get; set; }
            public decimal CheckAmount { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Attorney), FieldValidationType.DomainTypeIdOrKey)]
            public string SigningAttorney { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Claimant))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> PotentialClaimants { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Claimant))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> Claimants { get; set; } = new List<string>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ClaimantTracts { get; set; } = new List<string>();
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public string TaxCalculationMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
            [TsNull, CanBeNull]
            public string PlanTitle { get; set; }
            public bool IsAmendedProofOfClaim { get; set; }
            public bool IncludeAdequateProtectionLanguage { get; set; }
        }
    }
}
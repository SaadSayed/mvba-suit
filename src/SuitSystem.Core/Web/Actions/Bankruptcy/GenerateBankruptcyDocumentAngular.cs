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
    public sealed class GenerateBankruptcyDocumentAngular : RequestHandler<GenerateBankruptcyDocumentAngular.Request, DocumentGenerationResultAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly ITemplateDataMapper _templateDataMapper;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateBankruptcyDocumentAngular(
            IMediator mediator,
            ITemplateDataMapper templateDataMapper)
        {
            _mediator = mediator;
            _templateDataMapper = templateDataMapper;
        }

        private DocumentGenerationResultAngularModel Generate(Request request)
        {
            var (bankruptcyCase, bankruptcyCaseAlert) = _mediator.TryGetBankruptcyCaseOrAlert(request.DocumentGeneration.EntityId);
            if (bankruptcyCase is null)
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = bankruptcyCaseAlert
                };
            }

            var (documentsModel, documentsModelAlert) = Convert(request);
            if (documentsModel is null)
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = documentsModelAlert
                };
            }

            var templateData = _mediator.Send(new GetTemplateData.Request(null, null, bankruptcyCase)).Result;
            var templateAggregateListContainer = new TemplateAggregateListContainer();
            _templateDataMapper.Map(documentsModel, templateData, templateAggregateListContainer);
            var documentGenerationStepResults = _mediator.Send(new GenerateDocumentsForBankruptcy.Request(bankruptcyCase, templateData, templateAggregateListContainer)).Result;
            var model = new DocumentGenerationResultAngularModel
            {
                DocumentTypeResults = documentGenerationStepResults
                    .Select(x =>
                    {
                        var result = new DocumentTypeGenerationResultAngularModel
                        {
                            DocumentType = GetDocumentTypesDropDownList.GetItem(x.DocumentType),
                            Alert = x.Result.ToAlert("Success")
                        };
                        if (!(x.Claimant is null))
                        {
                            result.Entity = new KeyValue(x.Claimant.Id, x.Claimant.Name);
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
            if (!(request.SigningAttorney?.SelectedValue is null))
            {
                var signingAttorney = _mediator.GetAttorney(request.SigningAttorney.SelectedValue.Id); // checked
                model.SigningAttorney = signingAttorney.Id;
            }

            model.CheckNumber = request.CheckNumber;
            model.CheckAmount = request.CheckAmount;
            model.TaxYears = request.TaxYears;
            model.DocumentTypes = request.DocumentGeneration.DocumentTypes.Join("/"); // document type is string document description ?
            model.TaxCalculationMonth = GetMonthsDropDownList.TryGetSelectedMonth(request.TaxCalculationMonth)?.MonthNumber;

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

            model.SelectedClaimantIds = request.Claimants
                .Where(x => x.Selected)
                .Select(x => x.Id) // checked
                .ToList();

            if (!(request.PotentialClaimants is null))
            {
                model.SelectedPotentialClaimantIds = request.PotentialClaimants
                    .Where(x => x.Selected)
                    .Select(x => x.Id) // checked
                    .ToList();
            }

            model.SelectedClaimantTracts = request.ClaimantTracts.Where(x => x.Selected).Select(x => x.Id).ToList();
            foreach (var id in model.SelectedClaimantTracts.Distinct())
            {
                var (tract, alert) = _mediator.TryGetBankruptcyTractOrAlert(id.ToString()); // not checked
                if (tract is null)
                {
                    return new Tuple<BankruptcyDocumentsModel, Alert>(null, alert);
                }
            }
            return new Tuple<BankruptcyDocumentsModel, Alert>(model, null);
        }

        protected override DocumentGenerationResultAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = alert
                };
            }

            if (!request.DocumentGeneration.IsValidRequestComponent(out var validationAlert))
            {
                return new DocumentGenerationResultAngularModel
                {
                    Alert = validationAlert
                };
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DocumentGenerationResultAngularModel>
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
            [TsNull, CanBeNull, ValidationType(typeof(Attorney), FieldValidationType.DomainTypeId)]
            public DropDownListRequestModelHavingSelectedValueWithId SigningAttorney { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Claimant))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithIdAndSelected> PotentialClaimants { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Claimant))]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithIdAndSelected> Claimants { get; set; } = new List<SelectedValueWithIdAndSelected>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<SelectedValueWithIdAndSelected> ClaimantTracts { get; set; } = new List<SelectedValueWithIdAndSelected>();
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public DropDownListRequestModelHavingSelectedValueWithId TaxCalculationMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
            [TsNull, CanBeNull]
            public string PlanTitle { get; set; }
            public bool IsAmendedProofOfClaim { get; set; }
            public bool IncludeAdequateProtectionLanguage { get; set; }
        }
    }
}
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
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyDocumentGenerationAngularModel : RequestHandler<GetBankruptcyDocumentGenerationAngularModel.Request, BankruptcyDocumentGenerationAngularModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyDocumentGenerationAngularModel(
            IMediator mediator,
            IValidationService validationService)
        {
            _mediator = mediator;
            _validationService = validationService;
        }

        private BankruptcyDocumentGenerationAngularModel Get(BankruptcyCase bankruptcyCase, Request request)
        {

            var documentTypes = request.DocumentTypes.Select(DocumentType.GetFor).ToList();
            var signingAttorney = bankruptcyCase.SigningAttorney;
            var currentDateTime = _mediator.CurrentDateTime();
            var documentGenerationModel = _mediator.Send(new GetDocumentGenerationModel.Request(request.EntityType, documentTypes, request.DocumentCategory, request.EntityId)).Result;

            if (!documentGenerationModel.Alert.IsSuccess())
            {
                return new BankruptcyDocumentGenerationAngularModel
                {
                    Alert = documentGenerationModel.Alert
                };
            }
            var model = new BankruptcyDocumentGenerationAngularModel
            {
                DocumentGeneration = documentGenerationModel,
                HasSignDate = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSignDate>(documentTypes),
                HasSigningAttorney = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSigningAttorney>(documentTypes),
                HasTaxCalculationMonthAndYear = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedTaxCalculationMonthAndYear>(documentTypes),
                HasPlanTitle = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedPlanTitle>(documentTypes),
                HasClaimClass = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedClaimClass>(documentTypes),
                HasOptionToAmendProofOfClaim = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOptionToAmendProofOfClaim>(documentTypes),
                HasOptionToIncludeAdequateProtectionLanguage = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedOptionToIncludeAdequateProtectionLanguage>(documentTypes),
                HasPotentialClaimants = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedPotentialClaimants>(documentTypes),
                HasClaimants = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedClaimants>(documentTypes),
                HasTaxYears = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedTaxYears>(documentTypes),
                HasCheckDetails = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedCheckDetails>(documentTypes),
                HasSelectedClaimantTracts = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedSelectedClaimantTracts>(documentTypes),

                SignDate = currentDateTime,

                SigningAttorney = _mediator.Send(new GetActiveAndSelectedAttorneysDropDownList.Request(signingAttorney)).Result,
                TaxCalculationMonth = _mediator.Send(new GetMonthsDropDownList.Request(currentDateTime.Month)).Result,
                TaxCalculationYear = currentDateTime.Year,
                SecondaryAttorney = "None",
                PotentialClaimants = bankruptcyCase.PotentialClaimants.Select(x => new KeyValue(x.Id, x.Jurisdiction.ContractSortName)).ToList(),
                Claimants = bankruptcyCase.Claimants
                    .OrderBy(x => x.Jurisdiction.JurisdictionCode)
                    .Select(x => new KeyValue(x.Id, x.Jurisdiction.ContractSortName)
                    {
                        Selected = false
                    })
                    .ToList()
            };
            if (documentTypes.Any(x => x == DocumentType.AdminExpenseClaim))
            {
                model.ClaimTypes.Add(DocumentType.AdminExpenseClaim.Key);
            }

            if (documentTypes.Any(x => x == DocumentType.ProofOfClaim))
            {
                model.ClaimTypes.Add(DocumentType.ProofOfClaim.Key);
            }

            var validations = _validationService.For<BankruptcyDocumentGenerationAngularModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            if (!_mediator.Send(new BankruptcyCaseHasClaimants.Request(documentTypes, bankruptcyCase)).Result)
            {
                model.Alert = Alert.Failure("There are no claimants. Add claimants before you generate documents.");
            }

            return model;
        }

        protected override BankruptcyDocumentGenerationAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyDocumentGenerationAngularModel
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.EntityId); // checked
            return Get(bankruptcyCase, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyDocumentGenerationAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string EntityId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(DocumentSelectionType))]
            public string EntityType { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(DocumentType))]
            public IList<string> DocumentTypes { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(DocumentCategory))]
            public string DocumentCategory { get; set; } = "";
        }
    }
}
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateLetterTemplate : RequestHandler<UpdateLetterTemplate.Request, ReactResponseModel<LetterTemplateModel>>
    {
        private static readonly string LetterTemplateWasUpdated = "Letter Template was updated.";
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateLetterTemplate(
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<LetterTemplateModel> Update(RavenLetterTemplate letterTemplate, IHavePopulateLetterTemplateFields letterTemplateModel)
        {
            var populateAlert = _mediator.Send(new PopulateRavenLetterTemplate.Request(letterTemplateModel, letterTemplate)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<LetterTemplateModel>(null, populateAlert);
            }

            _ravenDbSaveService.Save(letterTemplate);

            var model = _mediator.Send(new ConvertToLetterTemplateModel.Request(letterTemplate)).Result;
            var response = new ReactResponseModel<LetterTemplateModel>(model, Alert.Success(LetterTemplateWasUpdated));
            return response;
        }

        protected override ReactResponseModel<LetterTemplateModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<LetterTemplateModel>(null, alert);
            }
            var letterTemplate = _ravenDbRepository.Get<RavenLetterTemplate>(request.Id);
            if (letterTemplate is null)
            {
                return new ReactResponseModel<LetterTemplateModel> { Alert = Alert.Failure("Could not find the letter template to update it. Refresh the page and try again.") };
            }
            return Update(letterTemplate, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<LetterTemplateModel>>, IHavePopulateLetterTemplateFields
        {
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string Description { get; set; }
            public bool IncludeSpanish { get; set; }
            [TsNotNull]
            public string RenkimLetterCode { get; set; } = "";
            [TsNull]
            public string TaxCodeYear { get; set; }
            [TsNull]
            public string TaxCodeDate { get; set; }
            [TsNull]
            public string DeadlineDate { get; set; }
            public bool CalculateDeadlineDate { get; set; }
            public string MaxAccounts { get; set; }

            [TsNull]
            public string TaxYearFilterType { get; set; }
            [TsNull]
            public string TaxYearBegin { get; set; }
            [TsNull]
            public string TaxYearEnd { get; set; }


            public bool SpecificYearSelection { get; set; }
            [TsNull]
            public string PriorYearRequirement { get; set; }
            [TsNull]
            public string CurrentYearRequirement { get; set; }


            [TsNull]
            public string CannotHaveTaxesBefore { get; set; }
            [TsNull]
            public string CannotHaveTaxesAfter { get; set; }
            [TsNull]
            public string MostRecentTaxesAfter { get; set; }


            [TsNull]
            public string RealTaxBefore { get; set; }
            [TsNull]
            public string RealTaxAfter { get; set; }
            [TsNull]
            public string PersonalTaxBefore { get; set; }
            [TsNull]
            public string PersonalTaxAfter { get; set; }
            [TsNull]
            public string OilTaxBefore { get; set; }
            [TsNull]
            public string OilTaxAfter { get; set; }
            [TsNull]
            public string MobileHomeTaxBefore { get; set; }
            [TsNull]
            public string MobileHomeTaxAfter { get; set; }
            [TsNull]
            public string OtherTaxBefore { get; set; }
            [TsNull]
            public string OtherTaxAfter { get; set; }
            [TsNull]
            public string UnknownTaxBefore { get; set; }
            [TsNull]
            public string UnknownTaxAfter { get; set; }

            // not TsNull but json convert seems to convert empty to null
            public IList<string> PropertyTypes { get; set; } = new List<string>();
            public bool IncludeBankruptcyAccounts { get; set; }
            [TsNotNull]
            public string ActiveSuits { get; set; } = "";
            [TsNotNull]
            public string Judgments { get; set; } = "";

            [TsNotNull]
            public string HalfPayInclude { get; set; } = "";
            [TsNotNull]
            public string QuarterPayInclude { get; set; } = "";

            [TsNotNull]
            public string HalfPayType { get; set; } = "";
            [TsNotNull]
            public string QuarterPayType { get; set; } = "";

            public bool NonDelinquentTaxRecords { get; set; }
            public bool NotSubjectToAttorneyFees { get; set; }

            [TsNull] // not TsNull but json convert seems to convert empty to null
            public IList<string> Holds { get; set; }
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
        }
    }
}
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateLetterTemplate : RequestHandler<CreateLetterTemplate.Request, ReactResponseModel<LetterTemplateModel>>
    {
        private static readonly string LetterTemplateWasSaved = "Letter Template was saved.";
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateLetterTemplate(
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<LetterTemplateModel> Save(IHavePopulateLetterTemplateFields letterTemplateModel)
        {
            var letterTemplate = new RavenLetterTemplate();

            var populateAlert = _mediator.Send(new PopulateRavenLetterTemplate.Request(letterTemplateModel, letterTemplate)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<LetterTemplateModel>(null, populateAlert);
            }

            letterTemplate.MaxNumberOfAccountsPerLetter = int.TryParse(letterTemplateModel.MaxAccounts, out var maxAccounts) ? maxAccounts : (int?)null;
            letterTemplate.ControlNumber = GetNewId();
            letterTemplate.Active = true;
            letterTemplate.DisplayOrderNumber = _mediator.Send(new GetAllLetterTemplates.Request()).Result.Count + 1;

            _ravenDbSaveService.Save(letterTemplate);
            var letterTemplateId = letterTemplate.Id;
            // var jsonBefore = letterTemplate.ToJson();
            // Repeat.Until(() =>
            // {
            //     new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1));
            //     var ravenLetterTemplate = _ravenDbRepository.Get<RavenLetterTemplate>(letterTemplateId);
            //     return !(ravenLetterTemplate is null) && ravenLetterTemplate.ToJson() == jsonBefore;
            // });

            NormalizeDisplayOrderNumbers();

            // display order number could have changed, so fetch it again
            letterTemplate = _ravenDbRepository.Get<RavenLetterTemplate>(letterTemplateId);

            // ReSharper disable once AssignNullToNotNullAttribute
            var model = _mediator.Send(new ConvertToLetterTemplateModel.Request(letterTemplate)).Result;
            var response = new ReactResponseModel<LetterTemplateModel>(model, Alert.Success(LetterTemplateWasSaved));
            return response;
        }

        private void NormalizeDisplayOrderNumbers()
        {
            // the new template should have a DisplayOrderNumber greater than existing active LetterTemplates
            // and less than the lowest DisplayOrderNumber of inactive LetterTemplates
            var ravenLetterTemplates = _mediator
                .GetAllLetterTemplates()
                .ToList();
            var letterTemplateIds = ravenLetterTemplates
                .OrderBy(x=>x.Active ? 0 : 1)
                .ThenBy(x=>x.DisplayOrderNumber)
                .Select(x=>x.Id)
                .ToList();

            _mediator.Send(new NormalizeLetterTemplateDisplayOrderNumbers.Request
            {
                SortOrder = letterTemplateIds
            }).Wait();
        }

        private string GetNewId()
        {
            var controlNumber = GetNewControlNumber.CreateRandomControlNumber();
            while (_mediator.Send(new GetRavenLetterTemplateControlNumberIsInUse.Request(controlNumber)).Result)
            {
                controlNumber = GetNewControlNumber.CreateRandomControlNumber();
            }
            return controlNumber;
        }

        protected override ReactResponseModel<LetterTemplateModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<LetterTemplateModel>(null, alert);
            }
            return Save(request);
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
            public string TaxYearFilterType { get; set; } = "";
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
        }
    }
}
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GenerateAdvancedCaseSearchWordFileFromSuitCaseSearchModel : RequestHandler<GenerateAdvancedCaseSearchWordFileFromSuitCaseSearchModel.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAdvancedCaseSearchWordFileFromSuitCaseSearchModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Build(IEnumerable<RavenSuitCase> suitCases, SuitCaseSearchModel searchModel)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var userCache = _mediator.CreateUserCache();
            var cases = suitCases
                .Select(x => GetCaseListing(x, subjurisdictionCache, userCache))
                .ToList();

            var resultsModel = new CaseSearchDataResultsModel
            {
                ReturnResultsMessage = $"Total results: {cases.Count}",
                List = cases
            };

            var formDataModel = _mediator.Send(new GetSuitCaseSearchFormDataModelFromSuitCaseSearchModel.Request(searchModel)).Result;
            formDataModel.IsCitationSearch = false;
            var tempFileName = _mediator.Send(new GenerateSuitCaseSearchTemplate.Request(resultsModel, formDataModel, "CaseSearchResults", _mediator.CurrentUser())).Result;
            var fileDownloadInfo = new FileDownloadInfo(tempFileName, ReportOutputType.Docx.MimeType, Path.GetFileName(tempFileName.Replace("CaseSearch", "")));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadAdvancedSuitCaseSearchWordFile.SessionKey, fileDownloadInfo, "Case Search")).Result;
        }

        private CaseListing GetCaseListing(RavenSuitCase x, SubjurisdictionCache subjurisdictionCache, UserCache userCache)
        {
            return new CaseListing
            {
                Id = x.CaseId,
                CauseNumber = x.CauseNumber,
                ControlNumber = x.ControlNumber,
                Styling = $"{x.PlaintiffStyling} vs. {x.DefendantStyling}",
                CreateDate = x.CreateDate.ConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976(),
                DateFiled = x.DateFiled.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976(),
                JudgmentDate = x.JudgmentDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC().DisplayAs_9_23_1976(),
                CaseStatus = _mediator.Send(new GetCaseStatus.Request(x)).Result,
                BaseTax = x.GetActiveTracts().Sum(y => y.BaseTax).FormatAsDollarValue(),
                JudgmentTotalDue = x.JudgmentTotalDue != 0 && x.JudgmentDate.HasValue ? x.JudgmentTotalDue.FormatAsDollarValue() : null,
                TotalDue = _mediator.Send(new CalculateCurrentTotalDue.Request(x, subjurisdictionCache)).Result.FormatAsDollarValue(),
                BankruptcyNumber = x.LinkedBankruptcyCaseNumbers.ToList().CombineAsEnglishSentence(),
                CaseAlert = _mediator.Send(new FormatCaseAlert.Request(x, userCache)).Result,
                AccountNumbers = x.GetActiveTracts().Where(xy => !xy.Inactive).Select(xy => xy.AccountNumber).OrderBy(xy => xy).Join(", ")
            };
        }

        protected override Alert Handle(Request request)
        {
            return Build(request.Cases, request.SearchModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IEnumerable<RavenSuitCase> cases, SuitCaseSearchModel searchModel)
            {
                Cases = cases;
                SearchModel = searchModel;
            }

            public IEnumerable<RavenSuitCase> Cases { get; }
            public SuitCaseSearchModel SearchModel { get; }
        }
    }
}
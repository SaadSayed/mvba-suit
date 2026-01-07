using System;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetDuplicateSuits : RequestHandler<GetDuplicateSuits.Request, SuitCaseSearchResultsModel>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDuplicateSuits(
            IRepository repository)
        {
            _repository = repository;
        }

        private SuitCaseSearchResultsModel Get()
        {
            var records = _repository.ExecuteRawSqlQuery(new DuplicateSuitsRawSqlQuery());
            var recordsCount = records.Count;
            var caseSearchResultsModel = new SuitCaseSearchResultsModel
            {
                TotalCount = recordsCount,
                ReturnResultsMessage = $"Search returned {recordsCount} results",
                List = records
                    .Select(GetSuitCaseListing)
                    .ToList()
            };
            if (recordsCount == 0)
            {
                caseSearchResultsModel.Alert = Alert.Success("No duplicate suits found.");
            }

            return caseSearchResultsModel;
        }

        private static SuitCaseListing GetSuitCaseListing(Record x)
        {
            return new SuitCaseListing
            {
                Id = x.GetField<string>("CaseId").ToInt32(),
                ControlNumber = x.GetField<string>("ControlNumber"),
                CauseNumber = x.GetField<string>("CauseNumber"),
                CreateDate = x.GetField<string>("DateCreated").ToDateTime().DisplayAs_9_23_1976(),
                DateFiled = x.GetField<string>("FileDate").ToDateTime().DisplayAs_9_23_1976(),
                FilingCounty = x.GetField<string>("FilingCounty"),
                SuitType = x.GetField<string>("SuitType").ToTitleCase(),
                InSale = x.GetField<string>("InSale"),
                InSetting = x.GetField<string>("InSetting"),
                PlaintiffStyling = x.GetField<string>("PlaintiffStyling"),
                DefendantStyling = x.GetField<string>("DefendantStyling")
            };
        }

        protected override SuitCaseSearchResultsModel Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseSearchResultsModel>
        {
        }
    }
}
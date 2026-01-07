using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GetSubjurisdictionLegalDescriptionDifferences : RequestHandler<GetSubjurisdictionLegalDescriptionDifferences.Request, DataloadSubjurisdictionLegalDescriptionDifferencesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSubjurisdictionLegalDescriptionDifferences(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadSubjurisdictionLegalDescriptionDifferencesModel GetChanges(string fileName, [CanBeNull] string subjurisdictionCode)
        {
            var data = _mediator.Send(new VerifyDataload.Request(fileName, subjurisdictionCode:subjurisdictionCode)).Result;
            var dataForSubjurisdiction = data.SubjurisdictionSums?.SingleOrDefault(x => x.SubjurisdictionCode == subjurisdictionCode);

            var result = new DataloadSubjurisdictionLegalDescriptionDifferencesModel
            {
                FileName = fileName,
                SubjurisdictionCode = subjurisdictionCode
            };

            if (!(dataForSubjurisdiction is null))
            {
                var problemData = dataForSubjurisdiction.TaxRecordsWhereLegalDescriptionChanged;
                foreach (var entry in problemData.OrderBy(x => x.AccountNumber).ThenBy(x => x.FileLineIds.Any() ? int.Parse(x.FileLineIds.First()) : 0))
                {
                    var dataloadLegalDescriptionDifferencesModel = new DataloadLegalDescriptionDifferencesModel
                    {
                        AccountNumbers = new List<DataloadAccountNumberEnterprisePropertyAccountIdModel> { new DataloadAccountNumberEnterprisePropertyAccountIdModel(entry.AccountNumber, entry.EnterprisePropertyAccountId) },
                        TaxYear = entry.TaxYear.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).ToYearRange(),
                        LegalDescription = entry.Legal,
                        ExistingLegalDescription = entry.ExistingLegal
                    };
                    result.Changes.Add(dataloadLegalDescriptionDifferencesModel);
                }
            }

            return result;
        }

        protected override DataloadSubjurisdictionLegalDescriptionDifferencesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadSubjurisdictionLegalDescriptionDifferencesModel
                {
                    Alert = alert
                };
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadSubjurisdictionLegalDescriptionDifferencesModel
                {
                    Alert = Alert.Failure("File '" + request.FileName + "' not found.")
                };
            }
            return GetChanges(request.FileName, request.SubjurisdictionCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadSubjurisdictionLegalDescriptionDifferencesModel>
        {
            public Request(string fileName, string subjurisdictionCode)
            {
                FileName = fileName;
                SubjurisdictionCode = subjurisdictionCode;
            }
            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull]  // file only contains code not key ValidationType(typeof(Subjurisdiction))
            public string SubjurisdictionCode { get; }
        }
    }
}
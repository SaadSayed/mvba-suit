using System;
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
    public sealed class GetSubjurisdictionOwnerDifferencesAngular : RequestHandler<GetSubjurisdictionOwnerDifferencesAngular.Request, DataloadPropertyTypeOwnerDifferencesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSubjurisdictionOwnerDifferencesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadPropertyTypeOwnerDifferencesModel GetChanges(string fileName, [CanBeNull] string subjurisdictionCode)
        {
            var data = _mediator.Send(new VerifyDataload.Request(fileName, subjurisdictionCode:subjurisdictionCode)).Result;
            var dataForSubjurisdiction = data.SubjurisdictionSums?.SingleOrDefault(x => x.SubjurisdictionCode == subjurisdictionCode);

            var result = new DataloadPropertyTypeOwnerDifferencesModel
            {
                FileName = fileName,
                PropertyTypeCode = subjurisdictionCode
            };

            if (!(dataForSubjurisdiction is null))
            {
                var problemData = dataForSubjurisdiction.TaxRecordsWhereOwnerChanged;
                foreach (var grp in problemData
                             .GroupBy(x => x.Owner + x.ExistingOwner)
                             .OrderBy(x => x.Key))
                {
                    var first = grp.First();
                    var change = new DataloadOwnerDifferencesModel
                    {
                        AccountNumbers = grp.Select(x => new DataloadAccountNumberEnterprisePropertyAccountIdModel(x.AccountNumber, x.EnterprisePropertyAccountId)).Distinct().OrderBy(x => x.AccountNumber).ToList(),
                        SubjurisdictionCode = string.Join(", ", grp.Select(x => x.SubjurisdictionCode).Distinct().OrderBy(x => x)),
                        TaxYear = grp.Select(x => x.TaxYear).ToYearRange(),
                        Owner = first.Owner.FormatAddress(),
                        ExistingOwner = first.ExistingOwner.FormatAddress()
                    };
                    change.CaseOnly = change.Owner.Replace(" ", "").Replace(",", "").Equals(change.ExistingOwner.Replace(" ", "").Replace(",", ""), StringComparison.CurrentCultureIgnoreCase);
                    result.Changes.Add(change);
                }
            }

            return result;
        }

        protected override DataloadPropertyTypeOwnerDifferencesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadPropertyTypeOwnerDifferencesModel
                {
                    Alert = alert
                };
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadPropertyTypeOwnerDifferencesModel
                {
                    Alert = Alert.Failure("File '" + request.FileName + "' not found.")
                };
            }
            return GetChanges(request.FileName, request.SubjurisdictionCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadPropertyTypeOwnerDifferencesModel>
        {
            public Request(string fileName, string subjurisdictionCode)
            {
                FileName = fileName;
                SubjurisdictionCode = subjurisdictionCode;
            }
            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull] // file only contains code not key ValidationType(typeof(Subjurisdiction))
            public string SubjurisdictionCode { get; }
        }
    }
}
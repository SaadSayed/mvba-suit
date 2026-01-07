using System;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GetPropertyTypeOwnerDifferencesAngular : RequestHandler<GetPropertyTypeOwnerDifferencesAngular.Request, DataloadPropertyTypeOwnerDifferencesModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertyTypeOwnerDifferencesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadPropertyTypeOwnerDifferencesModel GetChanges(string fileName, [CanBeNull] string propertyTypeCode)
        {
            var data = _mediator.Send(new VerifyDataload.Request(fileName, propertyTypeCode:propertyTypeCode)).Result;
            var dataForPropertyType = data.PropertyTypeSums?.SingleOrDefault(x => x.PropertyTypeCode == propertyTypeCode);

            var result = new DataloadPropertyTypeOwnerDifferencesModel
            {
                FileName = fileName,
                PropertyTypeCode = propertyTypeCode
            };

            if (!(dataForPropertyType is null))
            {
                var problemData = dataForPropertyType.TaxRecordsWhereOwnerChanged;
                foreach (var grp in problemData
                             .GroupBy(x => (x.Owner ?? "") + (x.ExistingOwner ?? ""))
                             .OrderBy(x => x.Key))
                {
                    var first = grp.First();
                    var dataloadOwnerDifferencesModel = new DataloadOwnerDifferencesModel
                    {
                        AccountNumbers = grp.Select(x => new DataloadAccountNumberEnterprisePropertyAccountIdModel(x.AccountNumber, x.EnterprisePropertyAccountId)).Distinct().OrderBy(x => x.AccountNumber).ToList(),
                        SubjurisdictionCode = string.Join(", ", grp.Select(x => x.SubjurisdictionCode).Distinct().OrderBy(x => x)),
                        TaxYear = grp.Select(x => x.TaxYear).ToYearRange(),
                        Owner = first.Owner.FormatAddress(),
                        ExistingOwner = first.ExistingOwner.FormatAddress()
                    };
                    dataloadOwnerDifferencesModel.CaseOnly = dataloadOwnerDifferencesModel.Owner.Replace(" ", "").Replace(",", "").Equals(dataloadOwnerDifferencesModel.ExistingOwner.Replace(" ", "").Replace(",", ""), StringComparison.CurrentCultureIgnoreCase);

                    result.Changes.Add(dataloadOwnerDifferencesModel);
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
            return GetChanges(request.FileName, request.PropertyTypeCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadPropertyTypeOwnerDifferencesModel>
        {
            public Request(string fileName, string propertyTypeCode)
            {
                FileName = fileName;
                PropertyTypeCode = propertyTypeCode;
            }

            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull, ValidationType(typeof(PropertyAccountType))]
            public string PropertyTypeCode { get; }
        }
    }
}
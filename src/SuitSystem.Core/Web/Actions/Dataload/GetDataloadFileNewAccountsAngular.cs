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
    public sealed class GetDataloadFileNewAccountsAngular : RequestHandler<GetDataloadFileNewAccountsAngular.Request, DataloadNewAccountsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadFileNewAccountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadNewAccountsModel GetNewAccounts(string fileName)
        {
            var data = _mediator.Send(new VerifyDataload.Request(fileName)).Result;
            // ReSharper disable once AssignNullToNotNullAttribute
            var newAccounts = data.SumsAndCounts.Last().NewAccounts;
            List<DataloadPreVerifyTaxRecordModel> taxRecords;
            if (data.SumsByYear is null)
            {
                taxRecords = new List<DataloadPreVerifyTaxRecordModel>();
            }
            else
            {
                taxRecords = data.SumsByYear.SelectMany(x => x.NewTaxRecords)
                    .Where(x => newAccounts.Contains(x.AccountNumber))
                    .ToList();
            }

            var result = new DataloadNewAccountsModel
            {
                FileName = fileName
            };

            if (newAccounts?.Count > 0)
            {
                var accounts = taxRecords.GroupBy(x => x.AccountNumber).ToDictionary(x => x.Key, x => x.ToList());
                foreach (var accountGroup in accounts.OrderBy(x => x.Key))
                {
                    var first = accountGroup.Value.First();
                    var add = new DataloadNewAccountDetailsModel
                    {
                        AccountNumber = accountGroup.Key,
                        OwnerFormatted = first.Owner.FormatAddress(),
                        Owner = first.Owner.ToOwner(),
                        BaseTaxDecimal = accountGroup.Value.Sum(x => x.BaseTax),
                        TaxYear = accountGroup.Value.Select(x => x.TaxYear).Distinct().ToYearRange()
                    };
                    result.Added.Add(add);
                }
            }

            result.Alert = Alert.Success("");

            return result;
        }

        protected override DataloadNewAccountsModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadNewAccountsModel
                {
                    Alert = alert
                };
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadNewAccountsModel
                {
                    Alert = Alert.Failure("File '" + request.FileName + "' not found.")
                };
            }
            return GetNewAccounts(request.FileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadNewAccountsModel>
        {
            public Request(string fileName)
            {
                FileName = fileName;
            }

            [TsNotNull, NotNull]
            public string FileName { get; }
        }
    }
}
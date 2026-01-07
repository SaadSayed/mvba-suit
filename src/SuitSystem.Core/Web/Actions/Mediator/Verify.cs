using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class Verify : RequestHandler<Verify.Request, DataloadVerifyResultModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public Verify(IMediator mediator)
        {
            _mediator = mediator;
        }

        private static DataloadVerifyResultModel ConvertToDataloadVerifyModel(DataloadPreVerifyModel source)
        {
            var result = source.MapTo<DataloadVerifyResultModel>();
            result.PropertyTypeSums = source.PropertyTypeSums is null ? new List<DataloadPreVerifyPropertyTypeSumFlatModel>() : source.PropertyTypeSums.Select(x => x.MapTo<DataloadPreVerifyPropertyTypeSumFlatModel>()).ToList();
            result.SubjurisdictionSums = source.SubjurisdictionSums is null ? new List<DataloadPreVerifySubjurisdictionSumFlatModel>() : source.SubjurisdictionSums.Select(x => x.MapTo<DataloadPreVerifySubjurisdictionSumFlatModel>()).ToList();
            result.SumsByYear = source.SumsByYear is null ? new List<DataloadPreVerifyYearSumFlatModel>() : source.SumsByYear.Select(x => x.MapTo<DataloadPreVerifyYearSumFlatModel>()).ToList();
            return result;
        }

        protected override DataloadVerifyResultModel Handle(Request request)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.Id);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadVerifyResultModel
                {
                    Alert = Alert.Failure("File '" + request.Id + "' not found.")
                };
            }
            var result = _mediator.Send(new VerifyDataload.Request(request.Id)).Result;
            var jurisdiction = _mediator.GetJurisdiction(result.JurisdictionId);
            result.Jurisdiction = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request(jurisdiction)).Result;
            result.PrimaryOrSecondary = _mediator.Send(new GetOrderTypesDropDownList.Request(OrderType.Primary)).Result;
            return ConvertToDataloadVerifyModel(result);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadVerifyResultModel>
        {
            public Request(string id)
            {
                Id = id;
            }

            public string Id { get; }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateCommonCoPlaintiff : RequestHandler<CreateCommonCoPlaintiff.Request, ReactResponseModel<CommonCoPlaintiffModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCommonCoPlaintiff(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonCoPlaintiffModel> Save(IHavePopulateCommonCoPlaintiffFields request)
        {
            var commonCoPlaintiff = GetOrCreateCommonCoPlaintiff(request);
            var populateAlert = _mediator.Send(new PopulateCommonCoPlaintiff.Request(request, commonCoPlaintiff)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CommonCoPlaintiffModel>(null, populateAlert);
            }

            var alert = _mediator.SaveToSqlServer(commonCoPlaintiff);
            alert = alert.BuildAlert<CommonCoPlaintiff>(Operation.Save);
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<CommonCoPlaintiffModel>(null, alert);
            }

            var converted = _mediator.Send(new ConvertToCommonCoPlaintiffModel.Request(commonCoPlaintiff)).Result;
            return new ReactResponseModel<CommonCoPlaintiffModel>(converted, alert);
        }

        [NotNull]
        private CommonCoPlaintiff GetOrCreateCommonCoPlaintiff([NotNull] IHavePopulateCommonCoPlaintiffFields source)
        {
            return _mediator.GetAllCommonCoPlaintiffs().FirstOrDefault(x => string.Equals(x.Name, source.Name, StringComparison.OrdinalIgnoreCase) && string.Equals(x.Address.Street, source.Address.Street, StringComparison.OrdinalIgnoreCase))
                   ?? new CommonCoPlaintiff();
        }

        protected override ReactResponseModel<CommonCoPlaintiffModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonCoPlaintiffModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonCoPlaintiffModel>>, IHavePopulateCommonCoPlaintiffFields
        {
            [TsNotNull]
            public RequestUsAddressModel Address { get; set; } = new RequestUsAddressModel();
            [TsNotNull]
            public string CoPlaintiffTypeId { get; set; } = "";
            [TsNull]
            public string ContactPersonName { get; set; }
            [TsNull]
            public string ContactPersonTitle { get; set; }
            [TsNotNull]
            public IList<string> CountyKeys { get; set; } = new List<string>();
            public bool IncludeInJudgment { get; set; }
            public bool IncludeInLetters { get; set; }
            public bool IncludeInPetition { get; set; }
            [TsNotNull]
            public string JudgmentLanguage { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNotNull]
            public string PetitionLanguage { get; set; } = "";
            [TsNotNull]
            public string ScheduleDisplayType { get; set; } = "";
        }
    }
}
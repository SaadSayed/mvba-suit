using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetEditCommonBankruptcyAttorneyViewModel : RequestHandler<GetEditCommonBankruptcyAttorneyViewModel.Request, ReactResponseModel<CommonBankruptcyAttorneyModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEditCommonBankruptcyAttorneyViewModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonBankruptcyAttorneyModel> Edit(CommonBankruptcyAttorney commonBankruptcyAttorney)
        {
 
            var commonBankruptcyAttorneyModel = _mediator.Send(new ConvertToCommonBankruptcyAttorneyModel.Request(commonBankruptcyAttorney)).Result;
            return new ReactResponseModel<CommonBankruptcyAttorneyModel>
            {
                Item = commonBankruptcyAttorneyModel
            };
        }

        protected override ReactResponseModel<CommonBankruptcyAttorneyModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonBankruptcyAttorneyModel>
                {
                    Alert = alert
                };
            }
            var commonBankruptcyAttorney = _mediator.GetCommonBankruptcyAttorney(request.CommonBankruptcyAttorneyId); // checked

            return Edit(commonBankruptcyAttorney);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonBankruptcyAttorneyModel>>
        {
            public Request(string commonBankruptcyAttorneyId)
            {
                CommonBankruptcyAttorneyId = commonBankruptcyAttorneyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonBankruptcyAttorney))]
            public string CommonBankruptcyAttorneyId { get; }
        }
    }
}
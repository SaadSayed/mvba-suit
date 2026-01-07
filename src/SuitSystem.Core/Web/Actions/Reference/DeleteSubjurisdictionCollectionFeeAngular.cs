using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteSubjurisdictionCollectionFeeAngular : RequestHandler<DeleteSubjurisdictionCollectionFeeAngular.Request, SubjurisdictionModel>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSubjurisdictionCollectionFeeAngular(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private SubjurisdictionModel Delete(SubjurisdictionCollectionFee collectionFee)
        {
            var subjurisdiction = collectionFee.Subjurisdiction;
            subjurisdiction.SubjurisdictionCollectionFees.Remove(collectionFee);

            var notification = _saveService.Delete<SubjurisdictionCollectionFee>(collectionFee.Id);
            var subjurisdictionModel = _mediator.Send(new ConvertToSubjurisdictionModel.Request(subjurisdiction)).Result;
            subjurisdictionModel.Alert = notification.ToAlert("Collection fee was successfully deleted.");
            return subjurisdictionModel;
        }

        protected override SubjurisdictionModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SubjurisdictionModel
                {
                    Alert = alert
                };
            }

            var collectionFee = _mediator.GetSubjurisdictionCollectionFee(request.Id); // checked

            return Delete(collectionFee);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubjurisdictionModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(SubjurisdictionCollectionFee))]
            public string Id { get; set; } = "";
        }
    }
}
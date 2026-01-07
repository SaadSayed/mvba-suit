using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteCommonCoPlaintiffById : RequestHandler<DeleteCommonCoPlaintiffById.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCommonCoPlaintiffById(
            IRepository repository,
            ISaveService saveService,
            IMediator mediator)
        {
            _repository = repository;
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(CommonCoPlaintiff coPlaintiff)
        {
            var tractCoPlaintiffs = _repository.GetAll(new GetTractCoPlaintiffsByCommonCoPlaintiff(coPlaintiff));
            var parties = _repository.GetAll(new GetPartiesByCommonCoPlaintiff(coPlaintiff));
            if (tractCoPlaintiffs.Any() || parties.Any())
            {
                return Alert.Failure("Cannot delete the Co-Plaintiff as it is used in one or more cases.");
            }

            var notification = _saveService.Delete<CommonCoPlaintiff>(coPlaintiff.Id);
            var alert = notification.BuildAlert<CommonCoPlaintiff>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var commonCoPlaintiff = _mediator.GetCommonCoPlaintiff(request.CommonCoPlaintiffId); // checked

            return Delete(commonCoPlaintiff);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string commonCoPlaintiffId)
            {
                CommonCoPlaintiffId = commonCoPlaintiffId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonCoPlaintiff))]
            public string CommonCoPlaintiffId { get; }
        }
    }
}
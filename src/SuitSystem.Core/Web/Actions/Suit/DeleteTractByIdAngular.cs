using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteTractByIdAngular : RequestHandler<DeleteTractByIdAngular.Request, Alert>
    {
        private const string CannotDeleteTractBecauseStatisticsHaveBeenGeneratedForThisCaseMessage = "Cannot delete this tract because Statistics have been generated for this case.";
        public const string CannotDeleteTractBecauseTheCaseHasBeenFiledMessage = "Cannot delete this tract because the case has been filed.";
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteTractByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(Tract tract)
        {
            if (tract.Inactive && !_mediator.CurrentUserPermissions().IsAdmin)
            {
                return Alert.Failure("Cannot delete a tract that has been dismissed.");
            }

            if (!_mediator.Send(new GetSuitCaseCanBeDeleted.Request(tract.Case)).Result)
            {
                return Alert.Failure(tract.Case.FileDate.HasValue ? CannotDeleteTractBecauseTheCaseHasBeenFiledMessage : CannotDeleteTractBecauseStatisticsHaveBeenGeneratedForThisCaseMessage);
            }

            var @case = tract.Case;

            foreach (var saleTract in tract.SaleTracts)
            {
                var saleTractSale = saleTract.Sale;
                // ReSharper disable once AssignNullToNotNullAttribute
                saleTract.Sale = null;
                _saveService.Delete<SaleTract>(saleTract.Id);
                saleTractSale.Tracts.Remove(saleTract);
            }

            var defendants = tract.Defendants.ToList();
            tract.Defendants.Clear();
            foreach (var defendant in defendants)
            {
                defendant.UnlinkTract(tract);
                _saveService.Save(defendant);
            }

            var notification = _saveService.Delete<Tract>(tract.Id);
            @case.Tracts.Remove(tract);
            if (notification.IsSuccess())
            {
                _mediator.SaveToSqlServer(@case);
            }
            return notification.BuildAlert<Tract>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tract = _mediator.GetTract(request.Id); // checked

            return Delete(tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string Id { get; set; } = "";
        }
    }
}
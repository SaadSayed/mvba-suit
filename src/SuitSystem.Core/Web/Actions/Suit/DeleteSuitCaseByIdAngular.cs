using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteSuitCaseByIdAngular : RequestHandler<DeleteSuitCaseByIdAngular.Request, Alert>
    {
        public const string CaseCannotBeDeletedLettersOrDocumentsHaveAlreadyBeenGeneratedForThisCase = "Case cannot be deleted! Letters or Documents have already been generated for this case.";
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSuitCaseByIdAngular(
            IMediator mediator,
            ISaveService saveService,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _saveService = saveService;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Delete(Case @case)
        {
            if (!_mediator.Send(new GetSuitCaseCanBeDeleted.Request(@case)).Result)
            {
                return Alert.Failure(CaseCannotBeDeletedLettersOrDocumentsHaveAlreadyBeenGeneratedForThisCase);
            }

            var notification = new Notification();
            try
            {
                _ravenDbSaveService.Delete<RavenSuitCase>(@case.Id.ToString());
                _saveService.ExecuteNonQuery(new DeleteSuitCaseNonQuery(@case.Id, _mediator.CurrentUserPermissions().IsAdmin));
                // prevents StaleStateException on commit
                var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
                if (unitOfWork is UnitOfWork)
                {
                    // CurrentSession does not exist in FakeUnitOfWork
                    unitOfWork.CurrentSession.Evict(@case);
                }
            }
            catch (Exception exception)
            {
                notification.Add(Notification.ErrorFor(exception.Message));
            }

            return notification.BuildAlert<Case>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var @case = _mediator.GetSuitCase(request.Id); // checked

            return Delete(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string Id { get; set; } = "";
        }
    }
}
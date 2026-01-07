using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteMultipleBankruptcyPacerNameCorrectionsById : RequestHandler<DeleteMultipleBankruptcyPacerNameCorrectionsById.Request, Alert>
    {
        private const string BankruptcyPacerNameCorrectionsDeletedMessage = "Bankruptcy Pacer name(s) were successfully deleted.";

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleBankruptcyPacerNameCorrectionsById(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        private Alert DeleteMultiple(IList<string> bankruptcyPacerNameCorrectionIds)
        {
            var alert = Alert.Empty();
            foreach (var id in bankruptcyPacerNameCorrectionIds)
            {
                if (!int.TryParse(id, out var intId))
                {
                    alert = Alert.Failure("'"+id+ "' is not a valid "+nameof(BankruptcyPacerNameCorrection)+" id.");
                    break;
                }
                alert = _saveService.Delete<BankruptcyPacerNameCorrection>(intId);
                if (!alert.IsSuccess())
                {
                    break;
                }
            }

            var alert2 = alert.ToAlert(BankruptcyPacerNameCorrectionsDeletedMessage);
            return alert2;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return DeleteMultiple(request.ItemIds);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(BankruptcyPacerNameCorrection)), ValidationFieldLabel("Name Correction")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}
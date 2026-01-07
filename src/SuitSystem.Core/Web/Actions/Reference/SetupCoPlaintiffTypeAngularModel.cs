using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SetupCoPlaintiffTypeAngularModel : RequestHandler<SetupCoPlaintiffTypeAngularModel.Request, CoPlaintiffTypeAngularModel>
    {
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupCoPlaintiffTypeAngularModel(
            IValidationService validationService)
        {
            _validationService = validationService;
        }

        protected override CoPlaintiffTypeAngularModel Handle(Request request)
        {
            var coPlaintiffTypeModel = new CoPlaintiffTypeAngularModel();
            var validations = _validationService.For<CoPlaintiffType, CoPlaintiffTypeAngularModel>().GetValidations(coPlaintiffTypeModel);
            coPlaintiffTypeModel.Validation = new ValidationModel(validations);
            return coPlaintiffTypeModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CoPlaintiffTypeAngularModel>
        {
        }
    }
}
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupTeaReportAngular : RequestHandler<SetupTeaReportAngular.Request, TeaReportRequestModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupTeaReportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TeaReportRequestModel GetTeaListRequestModel()
        {
            return new TeaReportRequestModel
            {
                County = _mediator.Send(new GetCountiesMultiSelect.Request()).Result,
                Validation = new ValidationModel
                {
                    Properties = new List<PropertyValidationModel>
                    {
                        new PropertyValidationModel
                        {
                            Property = nameof(TeaReportRequestModel.Year),
                            Rules = new RulesModel
                            {
                                NumbersOnly = true,
                                MinValue = SuitSystem.Core.Constants.Years.MinDateYear,
                                MaxValue = _mediator.CurrentDateTime().Year + 5
                            }
                        }
                    }
                }
            };
        }

        protected override TeaReportRequestModel Handle(Request request)
        {
            var requestModel = GetTeaListRequestModel();
            return requestModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TeaReportRequestModel>
        {
        }
    }
}
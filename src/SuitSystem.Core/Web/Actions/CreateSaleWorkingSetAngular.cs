using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class CreateSaleWorkingSetAngular : RequestHandler<CreateSaleWorkingSetAngular.Request, WorkingSetSavedResult>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSaleWorkingSetAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private WorkingSetSavedResult Save(int countyId, DateTime saleDate, string requestName)
        {
            var workingSetType = WorkingSetType.Sale;
            var workingSetModel = new WorkingSetModel2
            {
                Name = requestName,
                WorkingSetType = workingSetType.Key,
                SaleDate = saleDate,
                County = countyId
            };
            _mediator.Send(new CreateNewWorkingSet.Request(workingSetModel)).Wait();

            return new WorkingSetSavedResult
            {
                Alert = workingSetModel.Alert,
                Identifier = workingSetModel.Id.ToString(),
                DisplayText = workingSetModel.DisplayName
            };
        }

        protected override WorkingSetSavedResult Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new WorkingSetSavedResult
                {
                    Alert = alert
                };
            }
            var county = _mediator.GetCounty(request.SelectedCounty); // checked
            var saleDate = request.SaleDate.GetDate(); // checked
            return Save(county.Id, saleDate, request.Name);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkingSetSavedResult>
        {
            [TsNotNull, NotNull]
            public string Name { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string SaleDate { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeIdOrKey)]
            public string SelectedCounty { get; set; } = "";
        }
    }
}
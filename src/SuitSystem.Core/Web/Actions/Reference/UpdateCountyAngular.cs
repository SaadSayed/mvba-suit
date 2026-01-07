using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateCountyAngular : RequestHandler<UpdateCountyAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCountyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(County county, Request request)
        {
            if (!request.IsValid<County>(out var alert))
            {
                return alert;
            }

            county.CountyNumber = request.CountyNumber;
            county.CountySeat = request.CountySeat;
            county.TaxMasterTitle = request.TaxMasterTitle;
            county.TaxMasterName = request.TaxMasterName;
            county.Name = request.Name ?? "";

            {
                county.ServiceOfficer = null;
                if (!(request.ServiceOfficer?.SelectedValue?.Key is null))
                {
                    county.ServiceOfficer = ServiceOfficer.GetFor(request.ServiceOfficer.SelectedValue.Key);
                }
            }

            {
                county.SalesOfficer = null;
                if (!(request.SalesOfficer?.SelectedValue?.Key is null))
                {
                    county.SalesOfficer = ServiceOfficer.GetFor(request.SalesOfficer.SelectedValue.Key);
                }
            }

            {
                county.UsAttorney = null;
                if (!(request.FederalAttorney?.SelectedValue is null))
                {
                    var federalAttorney = _mediator.TryGetUsAttorney(request.FederalAttorney.SelectedValue.Id); // checked
                    county.UsAttorney = federalAttorney;
                }
            }

            county.NumberOfCitations = request.NumberOfCitations;
            county.OutOfCountyPostage = request.OutOfCountyPostage;
            county.CertifiedMailInStatePostage = request.CertifiedMailInStatePostage;
            county.CertifiedMailOutOfStatePostage = request.CertifiedMailOutOfStatePostage;

            var suitProcessingInstructions = _mediator.TryGetSuitProcessingInstruction(county.Key);
            if (suitProcessingInstructions is null && !string.IsNullOrEmpty(request.SuitProcessingInstructions))
            {
                suitProcessingInstructions = new SuitProcessingInstruction
                {
                    CountyKey = county.Key
                };
            }

            if (!(suitProcessingInstructions is null))
            {
                suitProcessingInstructions.Instructions = request.SuitProcessingInstructions;
                _mediator.Send(new SaveSuitProcessingInstructionToRavenDb.Request(suitProcessingInstructions)).Wait();
            }

            if (county.EFilingApi is null)
            {
                county.EFilingApi = EFilingApi.GetDefault();
            }

            var notification = _mediator.SaveToSqlServer(county);
            return notification.BuildAlert<County>(Operation.Save);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var county = _mediator.GetCounty(request.Id);
            return Update(county, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IAmValidatable
        {
            public int CountyNumber { get; set; }
            [TsNull, CanBeNull]
            public string CountySeat { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
            [TsNull, CanBeNull]
            public string Name { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(ServiceOfficer))]
            public DropDownListRequestModelHavingSelectedValueWithKey SalesOfficer { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(ServiceOfficer))]
            public DropDownListRequestModelHavingSelectedValueWithKey ServiceOfficer { get; set; }
            [TsNull, CanBeNull]
            public string TaxMasterName { get; set; }
            [TsNull, CanBeNull]
            public string TaxMasterTitle { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(USAttorney))]
            public DropDownListRequestModelHavingSelectedValueWithId FederalAttorney { get; set; }

            public int NumberOfCitations { get; set; }
            public bool OutOfCountyPostage { get; set; }
            public bool CertifiedMailInStatePostage { get; set; }
            public bool CertifiedMailOutOfStatePostage { get; set; }
            public string SuitProcessingInstructions { get; set; }
        }
    }
}
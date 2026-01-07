using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCountyModel : RequestHandler<ConvertToCountyModel.Request, CountyModel>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCountyModel(
            IValidationService validationService,
            IMediator mediator,
            IRepository repository)
        {
            _validationService = validationService;
            _mediator = mediator;
            _repository = repository;
        }

        private CountyModel Convert(County source)
        {
            if (source is null)
            {
                return new CountyModel();
            }

            // ReSharper disable UseObjectOrCollectionInitializer
            var model = new CountyModel();
            model.Id = source.Id;
            model.Name = source.Name;
            model.CountySeat = source.CountySeat;
            model.DisplayCountyNumber = source.DisplayCountyNumber;
            model.CountyNumber = source.CountyNumber;
            model.TaxMasterName = source.TaxMasterName;
            model.TaxMasterTitle = source.TaxMasterTitle;
            model.ServiceOfficer = _mediator.Send(new GetServiceOfficersDropDownList.Request(source.ServiceOfficer)).Result;
            model.SalesOfficer = _mediator.Send(new GetServiceOfficersDropDownList.Request(source.SalesOfficer)).Result;
            model.FederalAttorney = new DropDownListModel
            {
                SelectedValue = new KeyValue(source.UsAttorney?.Id ?? 0, $"{source.UsAttorney?.Division} ({source.UsAttorney?.District})"),
                Values = GetUsAttorneysOrderedByDivision().Select(x => new KeyValue(x.Id, $"{x.Division} ({x.District})")).ToList()
            };
            // ReSharper restore UseObjectOrCollectionInitializer

            var validations = _validationService.For<County, CountyModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            model.NumberOfCitations = source.NumberOfCitations;
            model.OutOfCountyPostage = source.OutOfCountyPostage;
            model.CertifiedMailInStatePostage = source.CertifiedMailInStatePostage;
            model.CertifiedMailOutOfStatePostage = source.CertifiedMailOutOfStatePostage;
            model.SuitProcessingInstructions = _mediator.TryGetSuitProcessingInstruction(source.Key)?.Instructions;

            return model;
        }

        private IOrderedEnumerable<USAttorney> GetUsAttorneysOrderedByDivision()
        {
            return _repository.GetAll<USAttorney>().OrderBy(x => x.Division);
        }

        protected override CountyModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CountyModel>
        {
            public Request([CanBeNull] County source)
            {
                Source = source;
            }

            [CanBeNull]
            public County Source { get; }
        }
    }
}
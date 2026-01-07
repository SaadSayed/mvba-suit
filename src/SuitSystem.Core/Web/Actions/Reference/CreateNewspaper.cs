using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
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
    public sealed class CreateNewspaper : RequestHandler<CreateNewspaper.Request, ReactResponseModel<NewspaperModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateNewspaper(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private ReactResponseModel<NewspaperModel> Save(IHavePopulateNewspaperFields request)
        {
            var county = _mediator.GetCounty(request.County); // checked

            var newspapers = _repository.GetAll(new GetNewspapersByCountyQuery(county));
            var newspaper = newspapers.SingleOrDefault(x => string.Equals(x.Name, request.Name, StringComparison.OrdinalIgnoreCase)) ?? new Newspaper();

            var populateAlert = _mediator.Send(new PopulateNewspaper.Request(request, newspaper)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<NewspaperModel>(null, populateAlert);
            }

            newspaper.Inactive = false;

            var alert = _mediator.SaveToSqlServer(newspaper);
            alert = alert.BuildAlert<Newspaper>(Operation.Save);
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<NewspaperModel>(null, alert);
            }

            var model = _mediator.Send(new ConvertToNewspaperModel.Request(newspaper)).Result;
            return new ReactResponseModel<NewspaperModel>(model, alert);
        }

        protected override ReactResponseModel<NewspaperModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<NewspaperModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<NewspaperModel>>, IHavePopulateNewspaperFields
        {
            [TsNull]
            public RequestUsAddressModel Address { get; set; }
            [TsNotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeIdOrKey), ValidationIsNotPrimaryKeyForThisRequest]
            public string County { get; set; } = "";
            [TsNull]
            public RequestPhoneModel Fax { get; set; }
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public string Comment { get; set; }
            [TsNull]
            public string ContactName { get; set; }
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNull]
            public string Email { get; set; }
            [TsNull]
            public string PublicationDay { get; set; }
        }
    }
}
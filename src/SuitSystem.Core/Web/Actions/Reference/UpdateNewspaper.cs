using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateNewspaper : RequestHandler<UpdateNewspaper.Request, ReactResponseModel<NewspaperModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateNewspaper(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<NewspaperModel> Update(Newspaper newspaper, IHavePopulateNewspaperFields request)
        {

            var populateAlert = _mediator.Send(new PopulateNewspaper.Request(request, newspaper)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<NewspaperModel>(null, populateAlert);
            }

            var alert = _mediator.SaveToSqlServer(newspaper);
            alert = alert.BuildAlert<Newspaper>(Operation.Save);
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<NewspaperModel>(null, alert);
            }

            var converted = _mediator.Send(new ConvertToNewspaperModel.Request(newspaper)).Result;
            return new ReactResponseModel<NewspaperModel>(converted, alert);
        }

        protected override ReactResponseModel<NewspaperModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<NewspaperModel>(null, alert);
            }

            var newspaper = _mediator.GetNewspaper(request.Id); // checked

            return Update(newspaper, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<NewspaperModel>>, IHavePopulateNewspaperFields
        {
            [TsNull]
            public RequestUsAddressModel Address { get; set; }

            [TsNotNull]
            public string County { get; set; } = "";
            [TsNull]
            public RequestPhoneModel Fax { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Newspaper))]
            public string Id { get; set; } = "";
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
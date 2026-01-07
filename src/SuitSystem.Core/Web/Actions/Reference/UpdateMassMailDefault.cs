using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateMassMailDefault : RequestHandler<UpdateMassMailDefault.Request, Alert>
    {
        public const string MassMailDefaultsWereSuccessfullySaved = "Mass mail defaults were successfully saved.";
        private readonly IMediator _mediator;

        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateMassMailDefault(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private Alert Update(IHaveMassMailDefaults request)
        {
            var ravenJurisdictionMassMailDefault = _mediator.Send(new ConvertToRavenJurisdictionMassMailDefault.Request(request)).Result;
            _ravenDbSaveService.Save(ravenJurisdictionMassMailDefault);
            var alert = Alert.Success(MassMailDefaultsWereSuccessfullySaved);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Update(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveMassMailDefaults
        {
            [TsNull]
            public string ContactName { get; set; }
            [TsNull]
            public string ContactType { get; set; }
            [TsNull]
            public string Phone { get; set; }
            [TsNull]
            public string Fax { get; set; }
            [TsNull]
            public string Email { get; set; }
            public decimal? MinimumTaxAmount { get; set; }
            [TsNotNull]
            public IList<SelectedValueWithKeyAndSelected> LetterAddresses { get; set; } = new List<SelectedValueWithKeyAndSelected>();
            [TsNotNull]
            public IList<SelectedValueWithKeyAndSelected> ReturnAddresses { get; set; } = new List<SelectedValueWithKeyAndSelected>();
            [TsNotNull]
            public IList<SelectedValueWithKeyAndSelected> LetterPhoneNumbers { get; set; } = new List<SelectedValueWithKeyAndSelected>();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId NumberOfLettersPerEnvelope { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithId NumberOfMonths { get; set; } = new DropDownListRequestModelHavingSelectedValueWithId();
            [TsNull]
            public string LetterName { get; set; }
            [TsNull]
            public string PayName { get; set; }
            [TsNull]
            public string PaymentInfo { get; set; }
            [TsNull]
            public string CreditCardStatement { get; set; }
            [TsNull]
            public string PayInPersonStatement { get; set; }
            [TsNull]
            public string SpecialParagraph1 { get; set; }
            [TsNull]
            public string SpecialParagraph2 { get; set; }
            [TsNull]
            public string Comments { get; set; }
            [TsNotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithKey Holds { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull]
            public string JurisdictionKey { get; set; } = "";
        }
    }
}
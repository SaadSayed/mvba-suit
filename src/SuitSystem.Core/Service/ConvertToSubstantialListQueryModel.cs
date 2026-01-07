using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using Hold = SuitSystem.Core.Domain.Hold;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class ConvertToSubstantialListQueryModel : RequestHandler<ConvertToSubstantialListQueryModel.Request, SubstantialListQueryModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSubstantialListQueryModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public SubstantialListQueryModel Convert(MassMailReportOptions options, Jurisdiction jurisdiction, IList<Hold> holds)
        {
            var queryModel = options.Map()
                    .WithCustomConversion((from, to) => from == typeof(string) && to == typeof(Option_IncludeExclude), from => ConvertToIncludeExclude((string)from))
                    .WithCustomConversion((from, to) => from == typeof(string) && to == typeof(Option_IncludeExcludeOnly), from => ConvertToIncludeExcludeOnly((string)from))
                    .WithCustomConversion((from, to) => from == typeof(string) && to == typeof(TaxYearFilterType), from => TaxYearFilterType.GetFor((string)from))
                    .WithCustomConversion((from, to) => from == typeof(string) && to == typeof(MustMustNotMay), from => MustMustNotMay.GetFor((string)from))
                    .WithCustomConversion((from, to) => from == typeof(string) && to == typeof(AmountType), from => AmountType.GetFor((string)from))
                    .WithCustomConversion((from, to) => from == typeof(string) && to == typeof(AccountsOrTaxRecords), from => AccountsOrTaxRecords.GetFor((string)from))
                    .To<SubstantialListQueryModel>()
                ;
            queryModel.CurrentDate = options.CurrentDateTime ?? _mediator.CurrentDate();
            queryModel.TaxCalculationMonth = options.CalculationMonth;
            queryModel.TaxCalculationYear = options.CalculationYear;
            queryModel.ExcludedHoldKeys = holds.Select(x => x.Key).Where(x => options.HoldKeys?.Contains(x) != true).ToList();
            queryModel.Jurisdiction = jurisdiction;
            queryModel.PropertyTypes = options.PropertyTypes?.ToList() ?? new List<string>();
            queryModel.SubjurisdictionKeys = options.SubjurisdictionKeys?.ToList() ?? new List<string>();
            queryModel.SelectSubjurisdictions = options.SelectSubjurisdictions;
            queryModel.YearRangeFrom = options.YearRangeFrom;
            queryModel.YearRangeTo = options.YearRangeTo;
            SetMustAndCannotOweValues(queryModel, options);
            if (options.CannotOweAnyTaxesBefore.HasValue)
            {
                queryModel.CannotOweAnyTaxesBefore = queryModel.CannotOweAnyTaxesBefore.HasValue ? Math.Max(options.CannotOweAnyTaxesBefore.Value, queryModel.CannotOweAnyTaxesBefore.Value) : options.CannotOweAnyTaxesBefore;
            }

            queryModel.CannotOweAnyTaxesAfter = options.CannotOweAnyTaxesAfter;
            queryModel.MostRecentTaxesMustBeAfter = options.MostRecentTaxesMustBeAfter;
            queryModel.RealPropertyTypeCannotOweAnyTaxesBefore = options.RealPropertyTypeCannotOweAnyTaxesBefore;
            queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter = options.RealPropertyTypeMostRecentTaxesMustBeAfter;
            queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore = options.PersonalPropertyTypeCannotOweAnyTaxesBefore;
            queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter = options.PersonalPropertyTypeMostRecentTaxesMustBeAfter;
            queryModel.OilPropertyTypeCannotOweAnyTaxesBefore = options.OilPropertyTypeCannotOweAnyTaxesBefore;
            queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter = options.OilPropertyTypeMostRecentTaxesMustBeAfter;
            queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore = options.OtherPropertyTypeCannotOweAnyTaxesBefore;
            queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter = options.OtherPropertyTypeMostRecentTaxesMustBeAfter;
            queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore = options.UnknownPropertyTypeCannotOweAnyTaxesBefore;
            queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter = options.UnknownPropertyTypeMostRecentTaxesMustBeAfter;
            queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore = options.MobileHomePropertyTypeCannotOweAnyTaxesBefore;
            queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = options.MobileHomePropertyTypeMostRecentTaxesMustBeAfter;

            if (!(options.RequireExcludeAccountsSubjurisdictionKeys is null))
            {
                queryModel.RequireExcludeAccountsSubjurisdictionKeys = options.RequireExcludeAccountsSubjurisdictionKeys.OrderBy(x => x).ToList();
                queryModel.RequireExcludeAccountsWithSelectedSubjurisdictions = options.RequireExcludeAccountsWithSelectedSubjurisdictions is null ? Option_IncludeExcludeOnly.Include : IncludeExcludeOnly.GetFor(options.RequireExcludeAccountsWithSelectedSubjurisdictions).EnumValue;
            }

            if (options.TaxRecordFilterType is null)
            {
                queryModel.TaxRecordFilterType = TaxYearFilterType.All;
            }

            return queryModel;
        }

        public static void SetMustAndCannotOweValues(SubstantialListQueryModel substantialListQueryModel, IHaveCurrentAndPriorYearRequirements source)
        {
            if (source.SpecificYearSelection)
            {
                var currentYearRequirement = MustMustNotMay.GetFor(source.CurrentYearRequirement);
                currentYearRequirement?.SetCurrentYearRequirement(substantialListQueryModel, source);

                var priorYearRequirement = MustMustNotMay.GetFor(source.PriorYearRequirement);
                priorYearRequirement?.SetPriorYearRequirement(substantialListQueryModel, source);
            }
        }

        private static Option_IncludeExclude ConvertToIncludeExclude(string s)
        {
            var option = IncludeExcludeOptions.GetFor(s);
            return option.Option;
        }

        private static Option_IncludeExcludeOnly ConvertToIncludeExcludeOnly(string s)
        {
            if (s is null)
            {
                return Option_IncludeExcludeOnly.Include;
            }

            var option = IncludeExcludeOnly.GetFor(s);
            return option.EnumValue;
        }

        protected override SubstantialListQueryModel Handle(Request request)
        {
            return Convert(request.Options, request.Jurisdiction, request.Holds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SubstantialListQueryModel>
        {
            public Request(MassMailReportOptions options, Jurisdiction jurisdiction, IList<Hold> holds)
            {
                Options = options;
                Jurisdiction = jurisdiction;
                Holds = holds;
            }

            public MassMailReportOptions Options { get; }
            public Jurisdiction Jurisdiction { get; }
            public IList<Hold> Holds { get; }
        }
    }
}
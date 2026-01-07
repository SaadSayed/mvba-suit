using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using NHibernate;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SaveTeaSchoolDistrictAngular : RequestHandler<SaveTeaSchoolDistrictAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveTeaSchoolDistrictAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private Alert Save(Request request)
        {
            var schoolDistrict = _mediator.TryGetSchoolDistrict(request.SchoolDistrict.Id);
            if (schoolDistrict is null)
            {
                return Alert.GetIdInvalidForTypeAlert<SchoolDistrict>(request.SchoolDistrict.Id.ToString());
            }
            schoolDistrict.Comments = request.Comments?.TrimIfLongerThan(4000).EmptyToNull();
            _repository.Save(schoolDistrict);

            var (fiscalDateForValidation, fiscalDateForValidationAlert) = request.FiscalDate.TryGetDateOrAlert("Fiscal Date");
            if (!fiscalDateForValidation.HasValue)
            {
                return fiscalDateForValidationAlert;
            }
            var fiscalDate = fiscalDateForValidation.Value;
            
            var (taxYear, taxYearAlert) = request.Year.TryGetYearOrAlert("year");
            if (taxYear is null)
            {
                return taxYearAlert;
            }

            var fiscalYear = NormalizeFiscalYear(fiscalDate.Year);
            if (fiscalYear != taxYear)
            {
                return Alert.Failure("The Fiscal Year End date appears to be invalid.");
            }

            fiscalYear = taxYear.Value;
            var entries = _mediator.Send(new GetAllTeaDataForSchoolDistrictAndFiscalYear.Request(request.SchoolDistrict.Id, fiscalYear)).Result.ToList();

            foreach (var entry in request.BeginningBalances)
            {
                Upsert(schoolDistrict, fiscalDate, entries, entry.Value, TeaDataType.BeginningBalance, entry.Year);
            }

            Upsert(schoolDistrict, fiscalDate, entries, request.TotalBeginningBalance, TeaDataType.TotalBeginningBalance, fiscalYear);

            Upsert(schoolDistrict, fiscalDate, entries, request.CurrentLevy, TeaDataType.Levy, fiscalYear - 1);
            Upsert(schoolDistrict, fiscalDate, entries, request.TotalLevy, TeaDataType.TotalLevy, fiscalYear);

            foreach (var entry in request.MaintenanceCollections)
            {
                Upsert(schoolDistrict, fiscalDate, entries, entry.Value, TeaDataType.MaintenanceCollection, entry.Year);
            }

            Upsert(schoolDistrict, fiscalDate, entries, request.TotalMaintenanceCollection, TeaDataType.TotalMaintenanceCollection, fiscalYear);

            foreach (var entry in request.DebtServiceCollections)
            {
                Upsert(schoolDistrict, fiscalDate, entries, entry.Value, TeaDataType.DebtServiceCollection, entry.Year);
            }

            Upsert(schoolDistrict, fiscalDate, entries, request.TotalDebtServiceCollection, TeaDataType.TotalDebtServiceCollection, fiscalYear);

            foreach (var entry in request.Adjustments)
            {
                Upsert(schoolDistrict, fiscalDate, entries, entry.Value, TeaDataType.Adjustment, entry.Year);
            }

            Upsert(schoolDistrict, fiscalDate, entries, request.TotalAdjustment, TeaDataType.TotalAdjustment, fiscalYear);

            foreach (var entry in request.EndingBalances)
            {
                Upsert(schoolDistrict, fiscalDate, entries, entry.Value, TeaDataType.EndingBalance, entry.Year);
            }

            Upsert(schoolDistrict, fiscalDate, entries, request.TotalEndingBalance, TeaDataType.TotalEndingBalance, fiscalYear);

            return Alert.Success("Your changes were saved.");
        }

        private int NormalizeFiscalYear(int fiscalYear)
        {
            var currentYear = _mediator.CurrentDateTime().Year;
            fiscalYear = Math.Min(Math.Max(fiscalYear, 1900), currentYear + 10);
            return fiscalYear;
        }

        private void Upsert(
            // ReSharper disable once SuggestBaseTypeForParameter
            SchoolDistrict schoolDistrict,
            DateTime fiscalDate,
            ICollection<TeaData> entries,
            int amount,
            // ReSharper disable once SuggestBaseTypeForParameter
            TeaDataType teaDataType,
            int year)
        {
            var teaData = entries.FirstOrDefault(x => x.Year == year && x.Type == teaDataType.Key);
            if (teaData is null)
            {
                teaData = new TeaData
                {
                    SchoolDistrict_Id = schoolDistrict.Id,
                    Type = teaDataType.Key,
                    Year = year
                };
                entries.Add(teaData);
            }

            teaData.FiscalYearEndingDate = fiscalDate;
            teaData.Amount = amount;
            try
            {
                _repository.SaveOrUpdate(teaData);
            }
            catch(NonUniqueObjectException)
            {
                // duplicate, keep the original
            }
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<TeaEntryModel> BeginningBalances { get; set; } = new List<TeaEntryModel>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<TeaEntryModel> EndingBalances { get; set; } = new List<TeaEntryModel>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<TeaEntryModel> DebtServiceCollections { get; set; } = new List<TeaEntryModel>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<TeaEntryModel> MaintenanceCollections { get; set; } = new List<TeaEntryModel>();
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<TeaEntryModel> Adjustments { get; set; } = new List<TeaEntryModel>();
            [TsNull, CanBeNull]
            public string Comments { get; set; }
            public int CurrentLevy { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string FiscalDate { get; set; } = "";
            [TsNotNull, NotNull]
            public SelectedValueWithId SchoolDistrict { get; set; } = new SelectedValueWithId();
            public int TotalAdjustment { get; set; }
            public int TotalBeginningBalance { get; set; }
            public int TotalDebtServiceCollection { get; set; }
            public int TotalEndingBalance { get; set; }
            public int TotalLevy { get; set; }
            public int TotalMaintenanceCollection { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string Year { get; set; } = "";
        }
    }
}
using System;
using System.Linq;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCauseListWrapper
	{
		private readonly CauseListItemModel[] _cases;

		public SubcutaneousCauseListWrapper(CauseListItemModel[] cases)
		{
			_cases = cases;
		}

		public SubcutaneousCauseListWrapper Save(string expectedMessage = null, bool expectSuccess=true)
		{
			var request = new UpdateCauseList.Request();
			foreach (var @case in _cases)
			{
				var filingCourt = @case.CourtType is null ? CourtType.CountyCourtAtLaw : CourtType.GetFor(@case.CourtType.Key);
				var model = new CauseListItemUpdateModel
				{
					Id = @case.Id,
					FileDate = @case.FileDate?.ToString(),
					CauseNumber = @case.CauseNumber,
					CourtType = GetCourtTypesDropDownList.GetItem(filingCourt).ToKeyValue(),
                    CourtNumber = @case.CourtNumber
				};
				var caseFilingCourt = @case.CourtNumber.SelectedValue ?? new KeyValue();
				model.CourtNumber.SelectedValue = caseFilingCourt;
				request.Items.Add(model);
			}

            SubcutaneousCauseListControllerWrapper.Update(request, expectedMessage, expectSuccess);
			return this;
		}

		public SubcutaneousCauseListWrapper SetFileDate(string caseId, DateTime? fileDate)
		{
			var caseIndex = _cases.Select((@case, i) => new
			{
				@case,
				i
			}).FirstOrDefault(x => x.@case.Id == caseId);
			if (!(caseIndex is null))
			{
				_cases[caseIndex.i].FileDate = fileDate;
			}
			return this;
		}

		public SubcutaneousCauseListWrapper SetCauseNumber(string caseId, string causeNumber)
		{
			var caseIndex = _cases.Select((@case, i) => new
			{
				@case,
				i
			}).FirstOrDefault(x => x.@case.Id == caseId);
			if (!(caseIndex is null))
			{
				_cases[caseIndex.i].CauseNumber = causeNumber;
			}
			return this;
		}

		public SubcutaneousCauseListWrapper SetFilingCourt(string caseId, StateCourt filingCourt)
		{
			var caseIndex = _cases.Select((@case, i) => new
			{
				@case,
				i
			}).FirstOrDefault(x => x.@case.Id == caseId);
			if (!(caseIndex is null))
			{
				_cases[caseIndex.i].CourtType = GetCourtTypesDropDownList.GetItem(CourtType.District).ToKeyValue();
				_cases[caseIndex.i].CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(filingCourt);
			}
			return this;
		}
	}
}
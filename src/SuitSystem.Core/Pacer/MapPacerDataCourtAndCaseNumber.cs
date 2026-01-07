using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Pacer
{
	[UsedImplicitly]
	public sealed class MapPacerDataCourtAndCaseNumber : NotificationHandler<MapPacerDataRequest>
	{
		private readonly IMediator _mediator;
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public MapPacerDataCourtAndCaseNumber(
			IRepository repository,
			IMediator mediator)
		{
			_repository = repository;
			_mediator = mediator;
		}

		public void Populate(BankruptcyCase @case, PacerDataGroup group, bool keepPartialCourt)
		{
			foreach (var line in group)
			{
				var trimmedLine = line.Trim();
				var state = GetState(trimmedLine);
				if (@case.Court is null && !(state is null))
				{
					var words = trimmedLine.Split(' ');
					var districtName = GetDistrictName(words);
					var division = GetDivisionName(words);
					FixOneOffValues(state, ref districtName, ref division);
					var bankruptcyCourt = _mediator.Send(new GetBankruptcyCourtByStateDistrictAndDivision.Request(state, districtName, division)).Result;
					@case.Court = bankruptcyCourt;
					if (bankruptcyCourt is null)
					{
						if (!string.IsNullOrEmpty(division))
						{
							var potentialCourt = _mediator.Send(new GetBankruptcyCourtByStateAndCity.Request(state, division)).Result;
							if (!(potentialCourt is null))
							{
								bankruptcyCourt = @case.Court = potentialCourt;
							}
						}
					}
					if (bankruptcyCourt is null && keepPartialCourt)
					{
						if (!string.IsNullOrEmpty(districtName) && !string.IsNullOrEmpty(division))
						{
							var partialCourt = _repository.GetAll(new GetBankruptcyCourtByDistrictAndDivision(districtName, null)).FirstOrDefault();
							if (!(partialCourt is null))
							{
								// corrects case if there is a difference
								districtName = partialCourt.District;
							}
						}

						@case.Court = new BankruptcyCourt
						{
							District = districtName,
							Division = division,
							State = state
						};
					}
				}
				if (@case.CaseNumber is null && trimmedLine.IndexOf("Bankruptcy Petition", StringComparison.OrdinalIgnoreCase) == 0)
				{
					var caseNumber = trimmedLine.Split().Last();
					var colonIndex = caseNumber.IndexOf(':');
					if (colonIndex != -1)
					{
						caseNumber = caseNumber.Substring(1 + colonIndex);
					}
					var tempCaseNumber = new string(caseNumber.Where(char.IsDigit).Take(7).ToArray());
					if (tempCaseNumber.Length == 7)
					{
						caseNumber = tempCaseNumber.Substring(0, 2) + "-" + tempCaseNumber.Substring(2);
					}
					@case.CaseNumber = caseNumber;
				}
			}
		}

		private static void FixOneOffValues(State state, ref string districtName, ref string division)
		{
			if (state is null)
			{
				return;
			}
			if (!(division is null))
			{
				if (division.IndexOf("ft. ", StringComparison.OrdinalIgnoreCase) == 0)
				{
					division = "Fort" + division.Substring(3);
				}
				else if (division.Equals("Old San Juan", StringComparison.OrdinalIgnoreCase))
				{
					division = "San Juan";
				}
			}
			switch (state.StateCode.ToUpper())
			{
				case "DE":
				{
					districtName = null;
					division = null;
					break;
				}
				case "ID":
				{
					if (string.Compare(division, "Coeur dAlene", StringComparison.CurrentCultureIgnoreCase) == 0)
					{
						division = "Coeur d'Alene";
					}
					break;
				}
				case "NY":
				{
					if (string.Compare(division, "New York City", StringComparison.CurrentCultureIgnoreCase) == 0 ||
					    string.Compare(division, "New York", StringComparison.CurrentCultureIgnoreCase) == 0)
					{
						division = "Manhattan";
					}
					break;
				}
			}
		}

		private static string GetDistrictName(IEnumerable<string> words)
		{
			return string.Join(" ", GetDistrictNameWords(words));
		}

		private static string[] GetDistrictNameWords(IEnumerable<string> words)
		{
			return words
				.TakeWhile(x => !string.Equals(x, "District", StringComparison.CurrentCultureIgnoreCase))
				.ToArray();
		}

		private static string GetDivisionName(IEnumerable<string> words)
		{
			var divisionName = string.Join(" ", GetDivisionNameWords(words))
				.Replace("(", "")
				.Replace(")", "")
				.Replace(" Office", "")
				.Replace(" Divisional", "")
				.Replace(" Division", "");
			var slashIndex = divisionName.IndexOf('/');
			if (slashIndex != -1)
			{
				divisionName = divisionName.Substring(0, slashIndex);
			}
			return divisionName;
		}

		private static string[] GetDivisionNameWords(IEnumerable<string> words)
		{
			return words
				.SkipWhile(x => !x.StartsWith("("))
				.ToArray();
		}

		private State GetState(string line)
		{
			var stateName = GetStateNameWords(line);
			var state = State.GetStateByName(stateName);
			return state;
		}

		private string GetStateNameWords(string line)
		{
			var stateNames = _mediator.GetStatesForCountryOrderedByDisplayOrderNumber(Country.UnitedStates)
				.Select(x => x.Description)
				.OrderByDescending(x => x.Length)
				.ToList();

			var stateName = stateNames.FirstOrDefault(x => line.IndexOf(x, StringComparison.OrdinalIgnoreCase) != -1);
			if (!(stateName is null))
			{
				return stateName;
			}

			return line
				.Split(' ')
				.SkipWhile(x => !string.Equals(x, "of", StringComparison.OrdinalIgnoreCase))
				.Skip(1)
				.TakeWhile(x => !x.StartsWith("("))
				.Where(x => char.IsUpper(x.First()))
				.ToArray()
				.Join(" ");
		}

		public bool IsMatch(PacerDataGroup group)
		{
			return group.Types.Contains(PacerDataGroupType.BankruptcyCourtAndCaseNumber);
		}

		protected override void Handle(MapPacerDataRequest notification)
		{
			if (!IsMatch(notification.Group))
			{
				return;
			}
			notification.AnyMatched = true;
			Populate(notification.BankruptcyCase, notification.Group, notification.KeepPartialCourt);
		}
	}
}
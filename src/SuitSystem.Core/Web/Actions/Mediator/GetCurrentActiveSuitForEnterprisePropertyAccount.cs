using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class GetCurrentActiveSuitForEnterprisePropertyAccount : RequestHandler<GetCurrentActiveSuitForEnterprisePropertyAccount.Request, SuitInformation>
	{
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public GetCurrentActiveSuitForEnterprisePropertyAccount(
			IRepository repository)
		{
			_repository = repository;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<SuitInformation>
		{
			public string EnterprisePropertyAccountId { get; }
			public string AccountMvbaSuitCauseNumber { get; }
			public DateTime? EarliestDelinquencyDate { get; }

			public Request(string enterprisePropertyAccountId, string accountMvbaSuitCauseNumber, DateTime? earliestDelinquencyDate)
			{
				EnterprisePropertyAccountId = enterprisePropertyAccountId;
				AccountMvbaSuitCauseNumber = accountMvbaSuitCauseNumber;
				EarliestDelinquencyDate = earliestDelinquencyDate;
			}
		}

		private SuitInformation GetCurrentActiveSuit(string enterprisePropertyAccountId, string accountMvbaSuitCauseNumber, DateTime? earliestDelinquencyDate)
		{
			var result = new SuitInformation();
			// If the answer to any of these questions is no, the account has no “active” suit: 
			//  1.	Is there a cause number? 

			var matchingTractPropertyAccounts = _repository.GetAll(new GetSuitCaseTractPropertyAccountByEnterprisePropertyAccountId.Request(enterprisePropertyAccountId)).ToList();

			if (!matchingTractPropertyAccounts.Any())
			{
				result.CauseNumber = null;
				result.JudgmentDate = null;
				if (!string.IsNullOrEmpty(accountMvbaSuitCauseNumber))
				{
					result.Comment = "Dataload account is not in any suits in iMPACT";
				}
				return result;
			}

			// 	2.	Is the tract active? 

			var activeTractPropertyAccounts = matchingTractPropertyAccounts
				.Where(x => !x.Inactive && !x.Tract.Inactive)
				.ToList();

			if (!activeTractPropertyAccounts.Any())
			{
				result.CauseNumber = null;
				result.JudgmentDate = null;
				if (!string.IsNullOrEmpty(accountMvbaSuitCauseNumber))
				{
					result.Comment = "Dataload account has at least one Tract Property Account but it is inactive";
				}
				return result;
			}

			var cases = activeTractPropertyAccounts.Select(x => x.Tract.Case).Distinct().ToList();

			var activeCases = cases.Where(x => !(x.CauseNumber is null) && !x.Inactive).ToList();

			// 	3.	Is the case active? 

			if (!activeCases.Any())
			{
				result.CauseNumber = null;
				result.JudgmentDate = null;
				if (!string.IsNullOrEmpty(accountMvbaSuitCauseNumber))
				{
					result.Comment = "Dataload account is in at least one suit but none of the suits are active";
				}
				return result;
			}

			var casesWithoutJudgment = activeCases.Where(x => !x.JudgmentDate.HasValue).ToList();
			var casesWithJudgmentTypeJudgment = activeCases.Where(x => x.JudgmentDate.HasValue && x.JudgmentType == JudgmentType.Judgment).ToList();

			//  4.	If there is a judgment date, is the judgment type “judgment”? 

			if (!casesWithoutJudgment.Any() && !casesWithJudgmentTypeJudgment.Any())
			{
				result.CauseNumber = null;
				result.JudgmentDate = null;
				if (!string.IsNullOrEmpty(accountMvbaSuitCauseNumber))
				{
					result.Comment = "Dataload is in at least one judgment but it is a court cost or take nothing judgment";
				}
				return result;
			}

			// 	5.	If there is a judgment date, is it on or after the earliest delinquency date? (Are there any tax records that would have been delinquent at the time of the judgment?) 

			var casesWithJudgmentTypeJudgmentAndJudgmentDateCompatibleWithEarliestDelinquencyDate = casesWithJudgmentTypeJudgment
				.Where(x => earliestDelinquencyDate is null || x.JudgmentDate >= earliestDelinquencyDate)
				.ToList();

			var caseLookup = casesWithoutJudgment.Concat(casesWithJudgmentTypeJudgmentAndJudgmentDateCompatibleWithEarliestDelinquencyDate).ToHashSet();

			var tractPropertyAccountsWithOrWithoutJudgment  = activeTractPropertyAccounts
				.Where(x => caseLookup.Contains(x.Tract.Case))
				.ToList();

			
			if (!tractPropertyAccountsWithOrWithoutJudgment.Any())
			{
				result.CauseNumber = null;
				result.JudgmentDate = null;
				result.Comment = "Dataload is in at least one judgment but the judgment date is before the applicable delinquency date";
				return result;
			}

			// The case with the most recent date filed or judgment date is most important.
			// Date filed and judgment date can be compared to one another.
			// A suit whose judgment date is newer than another suit’s file date wins.
			// A suit whose file date is newer than another suit’s judgment date wins. 
			var casesWithNewestFileOrJudgmentDate = tractPropertyAccountsWithOrWithoutJudgment
				.Select(x => x.Tract.Case)
				.GroupBy(x=>x.JudgmentDate??x.FileDate)
				.OrderByDescending(x=>x.Key)
				.Select(x=>x.First())
				.ToList();

			// 1.	Case Type priority from most to least important: 
			//  a.	Suit 
			//  b.	Tax Warrant 
			//  c.	Intervention 
			// same as StatisticDisplayOrderNumber

			var casesWithPreferredCaseType = casesWithNewestFileOrJudgmentDate
				.GroupBy(x => x.SuitType)
				.OrderBy(x => x.Key.StatisticDisplayOrderNumber)
				.First().ToList();

			result.CauseNumber = casesWithPreferredCaseType.First().CauseNumber;
			result.JudgmentDate = casesWithPreferredCaseType.First().JudgmentDate;
			return result;
		}

		protected override SuitInformation Handle(Request request)
		{
			return GetCurrentActiveSuit(request.EnterprisePropertyAccountId, request.AccountMvbaSuitCauseNumber, request.EarliestDelinquencyDate);
		}
	}


}
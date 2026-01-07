using System.Collections.Generic;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Tests.Core.Xpertdoc.Extensions.Domain
{
	[UsedImplicitly]
	public class CaseExtensionTests
	{
		[TestFixture]
		public class When_asked_to_Get_Title_Research_Fees
		{
			private Case _case;

			[SetUp]
			public void SetUp()
			{
				var caseFees = new List<CaseFee>
					{
						new CaseFee
							{
								Type = SuitCaseFeeType.Liens,
								Description = "Lien",
								Amount = 100m
							},
						new CaseFee
							{
								Type = SuitCaseFeeType.Other,
								Description = "Tax",
								Amount = 1000m
							}
					};
				_case = new Case();
				caseFees.ForEach(_case.CaseFees.Add);
			}

			[Test][Retry(2)]
			public void Should_return_0_if_there_is_no_Title_Research_Fees_in_the_list_of_SuitFees()
			{
				Assert.That(_case.GetTitleResearchFees().Item1, Is.EqualTo(0m));
			}

			[Test][Retry(2)]
			public void Should_return_Title_Research_Fees_in_the_list_of_SuitFees()
			{
				_case.CaseFees.Add(new CaseFee
					{
						Type = SuitCaseFeeType.TitleResearchFee,
						Description = SuitCaseFeesCost.TitleResearchFee.Description,
						Amount = 10m
					});
				Assert.That(_case.GetTitleResearchFees().Item1, Is.EqualTo(10m));
			}

			[Test][Retry(2)]
			public void Should_sum_Title_Research_Fees_if_there_are_multiple()
			{
				_case.CaseFees.Add(new CaseFee
					{
						Type = SuitCaseFeeType.TitleResearchFee,
						Description = SuitCaseFeesCost.TitleResearchFee.Description,
						Amount = 10m
					});
				_case.CaseFees.Add(new CaseFee
					{
						Type = SuitCaseFeeType.TitleResearchFee,
						Description = "Second one",
						Amount = 11m
					});
				Assert.That(_case.GetTitleResearchFees().Item1, Is.EqualTo(21m));
			}
		}
	}
}
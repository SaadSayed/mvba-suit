using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	public class ConvertToCoPlaintiffTaxSummaryForTemplatesTests
	{
		[TestFixture]
		public class When_asked_to_convert : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Should_not_return_JurisdictionTaxSummary_if_nothing_is_due()
			{
				var converter = IoCUtility.GetInstance<ConvertToCoPlaintiffTaxSummaryForTemplates>();
				var tract = new Tract();
				var tractCoPlaintiffAmount = new TractCoPlaintiffAmount
				{
					CurrentTotalDue = 0,
					Year = 2016
				};
				var tractCoPlaintiff = new TractCoPlaintiff
				{
					CommonCoPlaintiff = new CommonCoPlaintiff
					{
						Name = "Bob",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = State.Texas,
							ZipCode = "78665"
						},
						IncludeInPetition = true
					},
					TractCoPlaintiffAmounts = { tractCoPlaintiffAmount}
				};
				tract.TractCoPlaintiffs.Add(tractCoPlaintiff);
				var source = new List<Tract>
				{
					tract
				};
				var result = converter.Convert(source, DocumentType.Petition).ToList();
				result.Count.ShouldBeEqualTo(0);
			}
			[Test][Retry(2)]
			public void Should_return_JurisdictionTaxSummary_if_something_is_due()
			{
				var converter = IoCUtility.GetInstance<ConvertToCoPlaintiffTaxSummaryForTemplates>();
				var tract = new Tract();
				var tractCoPlaintiffAmount = new TractCoPlaintiffAmount
				{
					CurrentTotalDue = 1,
					Year = 2016
				};
				var tractCoPlaintiff = new TractCoPlaintiff
				{
					CommonCoPlaintiff = new CommonCoPlaintiff
					{
						Name = "Bob",
						Address = new Address
						{
							Street = "700 Jeffrey Way",
							City = "Round Rock",
							State = State.Texas,
							ZipCode = "78665"
						},
						IncludeInPetition = true
					},
					TractCoPlaintiffAmounts = { tractCoPlaintiffAmount}
				};
				tract.TractCoPlaintiffs.Add(tractCoPlaintiff);
				var source = new List<Tract>
				{
					tract
				};
				var result = converter.Convert(source, DocumentType.Petition).ToList();
				result.Count.ShouldBeEqualTo(1);
			}
		}
	}
}
using System;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToSuitCaseTractTaxRecordTests
	{
		[TestFixture]
		public class When_asked_to_convert_TractTaxRecordModel_to_TractTaxRecord : SubcutaneousIntegrationTestBase
		{
			private TractTaxRecord _expectedResult;
			private TractTaxRecord _result;
			private TaxRecordModel _source;
			private Subjurisdiction _subjurisdiction;
			private TractPropertyAccount _tractPropertyAccount;

			[Test][Retry(2)]
			public void Given_a_TractTaxRecord()
			{
				_source = new TaxRecordModel
				{
					BaseTax = 0.8m,
					DelinquencyDate = new DateTime(2010, 2, 12),
					SubjurisdictionId = 2,
					TaxYear = 2008,
					PropertyAccountId = 3
				};

				_subjurisdiction = new Subjurisdiction
				{
					Jurisdiction = new Jurisdiction { JurisdictionCode = "L1011", IsTaxCollectionJurisdiction = true },
					SubjurisdictionCode = "000"
				};
				Repository.Save(_subjurisdiction.Jurisdiction);
				Repository.Save(_subjurisdiction);
				_source.SubjurisdictionId = _subjurisdiction.Id;
				
				_tractPropertyAccount = new TractPropertyAccount();
				Repository.Save(_tractPropertyAccount);
				_source.PropertyAccountId = _tractPropertyAccount.Id;

				var mediator = IoCUtility.GetInstance<IMediator>();
				_result = mediator.Send(new ConvertToSuitCaseTractTaxRecord.Request(_source)).Result;

				_expectedResult = new TractTaxRecord
				{
					BaseTax = _source.BaseTax.GetValueOrDefault(),
					DelinquencyDate = _source.DelinquencyDate.GetValueOrDefault(),
					Subjurisdiction = _subjurisdiction,
					TaxYear = 2008,
					TractPropertyAccount = _tractPropertyAccount,
					CancelIndicator = CancelIndicatorType.No,
					PaidIndicator = PaidIndicatorType.No
				};

				var mapperTester = new MappingTester<TractTaxRecord>();
				var mapResult = mapperTester.Verify(_result, _expectedResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}
		}
	}
}
using System;
using System.Diagnostics;
using System.IO;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class UpdateSuitCaseFromModelTests
	{
		[TestFixture]
		public class When_asked_to_convert_CaseModel_to_Case : SubcutaneousIntegrationTestBase
		{
			private County _county;
			private StateCourt _court;
			private Case _expectedConvertResult;
			private LegalAssistant _legalAssistant;
			private Case _result;
			private UpdateSuitCaseAngular.Request _source;

			[Test][Retry(2)]
			public void Given_a_CaseModel__should_copy_the_data_to_the_Case()
			{
				var converter = IoCUtility.GetInstance<PopulateSuitCase>();
				Initialize_CaseModel();
				_result = new Case();
				converter.Populate(_source, _result);
				Verify_that_values_get_mapped();
			}

			[Test][Retry(2)]
			public void Given_an_existing_case_with_CaseTrackingId_and_CauseNumber_changes__should_clear_the_CaseTrackingId()
			{
				var converter = IoCUtility.GetInstance<PopulateSuitCase>();
                var legalAssistant = TestObjects.AnyLegalAssistant;
				var @case = new Case
				            {
					            ControlNumber = "C1234",
					            CauseNumber = "AAA",
					            CaseTrackingId = "BBB"
				            };
				Repository.Save(@case);
				var model = new SuitCaseModel
                            {
					            Id = @case.Id,
					            CauseNumber = "DDDD"
				            }.MapToRequest<CreateSuitCaseAngular.Request>(); 
                model.LegalAssistant.SelectedValue = new SelectedValueWithKey{Key = legalAssistant.Key};
                model.SuitType.SelectedKey = SuitType.Suit.Key;
				var alert = converter.Populate(model, @case);
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }
				@case.CauseNumber.ShouldBeEqualTo(model.CauseNumber);
				@case.CaseTrackingId.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_an_existing_case_with_CaseTrackingId_and_CauseNumber_changes_and_cached_search_result_does_not_exist__should_not_throw_due_to_missing_file()
			{
				var converter = IoCUtility.GetInstance<PopulateSuitCase>();

				var @case = new Case
				            {
					            ControlNumber = "C1234",
					            CauseNumber = "AAA",
					            CaseTrackingId = "BBB"
				            };
				Repository.Save(@case);
				var model = new UpdateSuitCaseAngular.Request
                {
					            Id = @case.Id.ToString(),
					            CauseNumber = "DDDD"
				            };
				converter.Populate(model, @case);
			}

			[Test][Retry(2)]
			public void Given_an_existing_case_with_CaseTrackingId_and_CauseNumber_changes_and_cached_search_result_exists__should_delete_search_file_from_eFileTexasCache()
			{
				var converter = IoCUtility.GetInstance<PopulateSuitCase>();

				var @case = new Case
				            {
					            ControlNumber = "C1234",
					            CauseNumber = "AAA",
					            CaseTrackingId = "BBB"
				            };
				Repository.Save(@case);
				var fileSystem = Subcutaneous.Wrappers.Subcutaneous.FileSystem;
				var cacheDir = IoCUtility.GetInstance<IMediator>().Send(new GetEFileTexasCodeCachePath.Request()).Result;
				var filePath = Path.Combine(cacheDir, CachedEfiletexasCaseFileType.CaseList.GetFileName(@case));
				using (var writer = fileSystem.CreateFile(filePath))
				{
					writer.Write("foo");
				}

				var model = new UpdateSuitCaseAngular.Request
                {
					            Id = @case.Id.ToString(),
					            CauseNumber = "DDDD"
				            };
				converter.Populate(model, @case);
				File.Exists(filePath).ShouldBeFalse();
			}

			private void Initialize_CaseModel()
			{
				_legalAssistant =TestObjects.AnyLegalAssistant;
				_county =TestObjects.AnyCounty;
				_court =TestObjects.AnyCourt;
                var @case = new Case();
                IoCUtility.GetInstance<IRepository>().Save(@case);

				_source = new UpdateSuitCaseAngular.Request
                {
                    Id = @case.Id.ToString(),
                    CauseNumber = " C1234 ",
                    DefendantStyling = "Defendant Styling" + Environment.NewLine,
                    PlaintiffStyling = "Plaintiff Styling" + Environment.NewLine,
                    County = new DropDownListRequestModelHavingSelectedValueWithId
                    {
                        SelectedValue = new SelectedValueWithId{Id = _county.Id}
                    },
                    CourtNumber = new DropDownListRequestModelHavingSelectedValueWithId
                    {
                        SelectedValue = new SelectedValueWithId{Id = _court.Id}
                    },
                    CourtType = new DropDownListRequestModelHavingSelectedValueWithKey
                    {
                        SelectedValue = GetCourtTypesDropDownList.GetItem(CourtType.CountyCourtAtLaw)
                    },
                    SuitType = new RadioButtonListRequestModelHavingSelectedKey
                    {
                        SelectedKey = GetSuitTypesRadioButtonList.GetItem(SuitType.Intervention).Key
                    },
                    FileDate = Convert.ToDateTime("12/10/2009").ToString(),
                    LegalAssistant = new DropDownListRequestModelHavingSelectedValueWithKey
                    {
                        SelectedValue = new SelectedValueWithKey{Key = _legalAssistant.Key}
                    },
                    JudgmentDate = Convert.ToDateTime("10/1/2009").ToString()
                };
			}

			private void Verify_that_values_get_mapped()
			{
                Debug.Assert(_source.CourtType != null, "_source.CourtType != null");
                _expectedConvertResult = new Case
				                         {
					                         CauseNumber = _source.CauseNumber?.Trim(),
					                         DefendantStyling = _source.DefendantStyling?.Trim(),
					                         PlaintiffStyling = _source.PlaintiffStyling?.Trim(),
					                         FilingCounty = _county,
					                         FilingCourt = _court,
                                             FilingCourtType = CourtType.GetFor(_source.CourtType.SelectedValue?.Key),
					                         SuitType = SuitType.Intervention,
					                         FileDate = Convert.ToDateTime("12/10/2009"),
					                         JudgmentDate = Convert.ToDateTime("10/1/2009"),
					                         LegalAssistant = _legalAssistant,
					                         ControlNumber = _result.ControlNumber,
					                         DateCreated = _result.DateCreated
				                         };

				var mapperTester = new MappingTester<Case>();
				var mapResult = mapperTester.Verify(_result, _expectedConvertResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}
		}
	}
}
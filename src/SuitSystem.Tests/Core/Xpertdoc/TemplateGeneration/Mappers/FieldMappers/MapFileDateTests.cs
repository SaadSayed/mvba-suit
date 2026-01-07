using System;
using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapFileDateTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapFileDate _mapper;
			private SelectedData _selectedData;
			private Target _target;
			private TemplateData _templateData;

			[SetUp]
			public void BeforeEachTest()
			{
				_target = new Target();
				_templateData = new TemplateData();
				_selectedData = new SelectedData
					{
						Defendants = new List<Defendant>()
					};
				var mocker = new RhinoAutoMocker<MapFileDate>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_the_Case_has_a_non_null_intervention_amended_file_date_and_the_user_chose_to_use_a_blank_for_the_petition_date()
			{
				Test.Verify(
					with_a_case,
					having_a_file_date_2010,
					and_an_intervention_amended_file_date_2017,
					and_the_user_chose_to_use_a_blank_for_the_petition_date,
					when_asked_to_map_to_the_target_object,
					should_not_use_a_date
					);
			}
			[Test][Retry(2)]
			public void Given_the_Case_has_a_non_null_petition_amended_file_date_and_the_user_chose_to_use_a_blank_for_the_petition_date()
			{
				Test.Verify(
					with_a_case,
					having_a_file_date_2010,
					and_a_petition_amended_file_date_2011,
					and_the_user_chose_to_use_a_blank_for_the_petition_date,
					when_asked_to_map_to_the_target_object,
					should_not_use_a_date
					);
			}

			[Test][Retry(2)]
			public void Given_the_Case_has_a_non_null_intervention_amended_file_date_and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date()
			{
				Test.Verify(
					with_a_case,
					having_a_file_date_2010,
					and_an_intervention_amended_file_date_2017,
					and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date,
					when_asked_to_map_to_the_target_object,
					should_use_the_intervention_amended_file_date
					);
			}

			[Test][Retry(2)]
			public void Given_the_Case_has_a_non_null_intervention_amended_more_recent_than_the_non_null_petition_file_date_and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date()
			{
				Test.Verify(
					with_a_case,
					having_a_file_date_2010,
					and_a_petition_amended_file_date_2011,
					and_an_intervention_amended_file_date_2017,
					and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date,
					when_asked_to_map_to_the_target_object,
					should_use_the_intervention_amended_file_date // because it is more recent
					);
			}
			[Test][Retry(2)]
			public void Given_the_Case_has_a_non_null_petition_amended_more_recent_than_the_non_null_intervention_file_date_and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date()
			{
				Test.Verify(
					with_a_case,
					having_a_file_date_2010,
					and_a_petition_amended_file_date_2018,
					and_an_intervention_amended_file_date_2017,
					and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date,
					when_asked_to_map_to_the_target_object,
					should_use_the_petition_amended_file_date // because it is more recent
					);
			}

			[Test][Retry(2)]
			public void Given_the_Case_has_a_non_null_petition_amended_file_date_and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date()
			{
				Test.Verify(
					with_a_case,
					having_a_file_date_2010,
					and_a_petition_amended_file_date_2011,
					and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date,
					when_asked_to_map_to_the_target_object,
					should_use_the_petition_amended_file_date
					);
			}

			[Test][Retry(2)]
			public void Given_the_Case_has_a_non_null_file_date_and_a_null_petition_amended_file_date_and_the_user_chose_to_use_a_blank_for_the_petition_date()
			{
				Test.Verify(
					with_a_case,
					having_a_file_date_2010,
					and_a_null_petition_amended_file_date,
					and_a_null_intervention_amended_file_date,
					and_the_user_chose_to_use_a_blank_for_the_petition_date,
					when_asked_to_map_to_the_target_object,
					should_not_use_a_date
					);
			}

			[Test][Retry(2)]
			public void Given_the_Case_has_a_non_null_file_date_and_a_null_petition_amended_file_date_and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date()
			{
				Test.Verify(
					with_a_case,
					having_a_file_date_2010,
					and_a_null_petition_amended_file_date,
					and_a_null_intervention_amended_file_date,
					and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date,
					when_asked_to_map_to_the_target_object,
					should_use_the_file_date
					);
			}

			public class Target : IHaveFileDate
			{
				public DateTime? FileDate { get; set; }
			}

			private void and_a_null_petition_amended_file_date()
			{
				_selectedData.Case.LatestPetitionAmendFileDate = null;
			}
			private void and_a_null_intervention_amended_file_date()
			{
				_selectedData.Case.LatestInterventionAmendFileDate = null;
			}

			private void and_a_petition_amended_file_date_2011()
			{
				_selectedData.Case.LatestPetitionAmendFileDate = new DateTime(2011, 6, 28);
			}
			private void and_a_petition_amended_file_date_2018()
			{
				_selectedData.Case.LatestPetitionAmendFileDate = new DateTime(2018, 2, 13);
			}

			private void and_an_intervention_amended_file_date_2017()
			{
				_selectedData.Case.LatestInterventionAmendFileDate = new DateTime(2017, 12, 31);
			}

			private void and_the_user_chose_to_use_a_blank_for_the_petition_date()
			{
				_templateData.UseBlankForFileDate = true;
			}

			private void and_the_user_did_not_choose_to_use_a_blank_for_the_petition_date()
			{
				_templateData.UseBlankForFileDate = false;
			}

			private void having_a_file_date_2010()
			{
				_selectedData.Case.FileDate = new DateTime(2010, 1, 18);
			}

			private void should_not_use_a_date()
			{
				_target.FileDate.ShouldBeNull();
			}

			private void should_use_the_petition_amended_file_date()
			{
				_target.FileDate.ShouldBeEqualTo(_selectedData.Case.LatestPetitionAmendFileDate);
			}
			private void should_use_the_intervention_amended_file_date()
			{
				_target.FileDate.ShouldBeEqualTo(_selectedData.Case.LatestInterventionAmendFileDate);
			}

			private void should_use_the_file_date()
			{
				_target.FileDate.ShouldBeEqualTo(_selectedData.Case.FileDate);
			}

			private void when_asked_to_map_to_the_target_object()
			{
				_mapper.MapTo(_target, _templateData, _selectedData);
			}

			private void with_a_case()
			{
				_selectedData.Case = new Case();
			}
		}
	}
}
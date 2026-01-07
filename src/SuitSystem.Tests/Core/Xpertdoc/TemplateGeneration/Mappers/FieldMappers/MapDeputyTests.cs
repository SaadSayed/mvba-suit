using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
    [UsedImplicitly]
    public class MapDeputyTests
    {
        [TestFixture]
        public class When_asked_to_map : IntegrationTestBase
        {
            private MapDeputy _mapper;
            private Target _target;
            private TemplateData _templateData;
            private SelectedData _selectedData;

            protected override void Before_Each_Test()
            {
                base.Before_Each_Test();
                _target = new Target();
                _templateData = new TemplateData();
                _selectedData = new SelectedData
                {
                    Case = new Case(),
                    Defendants = new List<Defendant>()
                };
                _mapper = new MapDeputy();
            }

            [Test][Retry(2)]
            public void Given_a_matching_target_with_null_Sale_and_no_manually_entered_deputy_name__should_not_set_the_deputy_name()
            {
                _selectedData.Sale = null;
                _templateData.DeputySaleOfficer = null;

                _mapper.MapTo(_target, _templateData, _selectedData);
                _target.HasDeputy.ShouldBeFalse();
                _target.DeputyName.ShouldBeNull();
            }

            [Test][Retry(2)]
            public void Given_a_matching_target_with_null_Sale_and_a_manually_entered_deputy_name__should_set_the_deputy_name()
            {
                _selectedData.Sale = null;
                _templateData.DeputySaleOfficer = "bob jones";

                _mapper.MapTo(_target, _templateData, _selectedData);
                _target.HasDeputy.ShouldBeTrue();
                _target.DeputyName.ShouldBeEqualTo(_templateData.DeputySaleOfficer);
            }

            [Test][Retry(2)]
            public void Given_a_matching_target_with_Sale_without_deputy_name_and_UseBlankDeputy_is_false_and_a_manually_entered_deputy_name__should_set_the_deputy_name()
            {
                _selectedData.Sale = new Sale
                {
                    DeputySaleOfficer = null,
                    UseBlankDeputy = false
                };
                _templateData.DeputySaleOfficer = "bob jones";

                _mapper.MapTo(_target, _templateData, _selectedData);
                _target.HasDeputy.ShouldBeTrue();
                _target.DeputyName.ShouldBeEqualTo(_templateData.DeputySaleOfficer);
            }
            [Test][Retry(2)]
            public void Given_a_matching_target_with_Sale_without_deputy_name_and_UseBlankDeputy_is_true_and_a_manually_entered_deputy_name__should_set_the_deputy_name()
            {
                _selectedData.Sale = new Sale
                {
                    DeputySaleOfficer = null,
                    UseBlankDeputy = false
                };
                _templateData.DeputySaleOfficer = "bob jones";

                _mapper.MapTo(_target, _templateData, _selectedData);
                _target.HasDeputy.ShouldBeTrue();
                _target.DeputyName.ShouldBeEqualTo(_templateData.DeputySaleOfficer);
            }
            [Test][Retry(2)]
            public void Given_a_matching_target_with_Sale_with_deputy_name_and_a_manually_entered_deputy_name__should_set_the_deputy_name_to_the_manually_entered_name()
            {
                _selectedData.Sale = new Sale
                {
                    DeputySaleOfficer = "mary jones",
                    UseBlankDeputy = false
                };
                _templateData.DeputySaleOfficer = "bob jones";

                _mapper.MapTo(_target, _templateData, _selectedData);
                _target.HasDeputy.ShouldBeTrue();
                _target.DeputyName.ShouldBeEqualTo(_templateData.DeputySaleOfficer);
            }
            [Test][Retry(2)]
            public void Given_a_matching_target_with_Sale_with_deputy_name_and_no_manually_entered_deputy_name__should_set_the_deputy_name_to_the_sale_deputy_name()
            {
                _selectedData.Sale = new Sale
                {
                    DeputySaleOfficer = "mary jones",
                    UseBlankDeputy = false
                };
                _templateData.DeputySaleOfficer = null;

                _mapper.MapTo(_target, _templateData, _selectedData);
                _target.HasDeputy.ShouldBeTrue();
                _target.DeputyName.ShouldBeEqualTo(_selectedData.Sale.DeputySaleOfficer);
            }
            [Test][Retry(2)]
            public void Given_a_matching_target_with_Sale_without_deputy_name_and_no_manually_entered_deputy_name_and_UseBlankDeputy_is_true__should_set_the_deputy_name_to_the_Blank_value()
            {
                _selectedData.Sale = new Sale
                {
                    DeputySaleOfficer = null,
                    UseBlankDeputy = true
                };
                _templateData.DeputySaleOfficer = null;

                _mapper.MapTo(_target, _templateData, _selectedData);
                _target.HasDeputy.ShouldBeTrue();
                _target.DeputyName.ShouldBeEqualTo(MapDeputy.Blank);
            }

            public class Target : IHaveDeputy
            {
                public string DeputyName { get; set; }
                public bool HasDeputy { get; set; }
            }
        }

    }
}
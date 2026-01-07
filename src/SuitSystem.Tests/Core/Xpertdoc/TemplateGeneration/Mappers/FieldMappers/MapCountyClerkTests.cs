using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapCountyClerkTests
	{
		[TestFixture]
		public class When_asked_to_map : IntegrationTestBase
		{
			private const string Clerk = "aspodk";
			private County _filingCounty;
			private MapCountyClerk _mapper;
			private SelectedData _selectedData;
			private Target _target;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_target = new Target();
				_filingCounty = new County
				                {
					                ClerkHandlesCiteByPost = true
				                };
				var address = new Address();
				_filingCounty.Clerks.Add(new Clerk
				                         {
					                         Name = Clerk,
					                         Address = address,
					                         ClerkType = ClerkType.DistrictClerk
				                         });
				var @case = new Case
				            {
					            FilingCounty = _filingCounty,
					            FilingCourt = new StateCourt
					                          {
						                          CourtType = CourtType.District
					                          }
				            };
				@case.Tracts.Add(new Tract
				                 {
					                 Id = 1
				                 });
				_selectedData = new SelectedData
				                {
					                Case = @case,
					                Defendants = new List<Defendant>()
				                };

				_mapper = IoCUtility.GetInstance<MapCountyClerk>();

			}

			[Test][Retry(2)]
			public void Given_a_matching_target()
			{
				_mapper.MapTo(_target, _selectedData);
				_target.ClerkContactDetails.ToLetterAddress().ShouldBeEqualTo("");
				_target.ClerkName.ShouldBeEqualTo(Clerk);
				_target.ClerkHandlesCiteByPost.ShouldBeTrue();
			}

			public class Target : IHaveCountyClerk
			{
				public string ClerkName { get; set; }
				public bool ClerkHandlesCiteByPost { get; set; }
				public ContactDetails ClerkContactDetails { get; set; }
			}
		}
	}
}
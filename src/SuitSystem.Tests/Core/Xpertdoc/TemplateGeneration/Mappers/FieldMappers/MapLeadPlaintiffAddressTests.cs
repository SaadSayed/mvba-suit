using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using StructureMap.AutoMocking;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapLeadPlaintiffAddressTests
	{
		[TestFixture]
		public class When_asked_to_map
		{
			private MapLeadPlaintiffAddress _mapper;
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
						Case = new Case(),
						Defendants = new List<Defendant>()
					};
				var mocker = new RhinoAutoMocker<MapLeadPlaintiffAddress>();
				_mapper = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_a_lead_plaintiff_with_client_subjurisdiction()
			{
				var address = new Address
					{
						Street = "123 Street"
					};
				_selectedData.Case.Parties.Add(new Party
					{
						PartyType = SuitCaseEntityType.Plaintiff,
						Name = "Bob",
						ClientSubjurisdiction = new Subjurisdiction
							{
								Jurisdiction = new Jurisdiction
									{
										MailingAddress = address
									}
							}
					});
				_selectedData.Case.Parties.Add(new Party
					{
						PartyType = SuitCaseEntityType.Plaintiff,
						Name = "John"
					});

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.LeadPlaintiffAddress.ShouldBeEqualTo($"{_selectedData.Case.Parties[0].Name}, {address.FormatUsingCommaSeparator()}");
			}

			[Test][Retry(2)]
			public void Given_a_lead_plaintiff_with_no_client_subjurisdiction()
			{
				var address = new Address
					{
						Street = "123 Street"
					};
				_selectedData.Case.Parties.Add(new Party
					{
						PartyType = SuitCaseEntityType.Plaintiff,
						Name = "Bob",
						ExternalAttorney = new NonMvbaAttorney
							{
								Address = address
							}
					});
				_selectedData.Case.Parties.Add(new Party
					{
						PartyType = SuitCaseEntityType.Plaintiff,
						Name = "John"
					});

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.LeadPlaintiffAddress.ShouldBeEqualTo($"{_selectedData.Case.Parties[0].Name}, {address.FormatUsingCommaSeparator()}");
			}

			public class Target : IHaveLeadPlaintiffAddress
			{
				public string LeadPlaintiffAddress { get; set; }
			}
		}
	}
}
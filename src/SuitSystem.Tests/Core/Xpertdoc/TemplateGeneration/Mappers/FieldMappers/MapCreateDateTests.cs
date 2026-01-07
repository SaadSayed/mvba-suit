using System;
using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Tests.Fakes;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapCreateDateTests
	{
		[TestFixture]
		public class When_asked_to_map : IntegrationTestBase
		{
			private DateTime _currentDate;
			private MapCreateDate _mapper;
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

				_currentDate = new DateTime(2011, 4, 5);
				((ITestSystemService)IoCUtility.GetInstance<ISystemService>()).SetCurrentDateTime(_currentDate); 
				_mapper = IoCUtility.GetInstance<MapCreateDate>();
			}

			[Test][Retry(2)]
			public void Given_template_data()
			{
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.CreateDate.ShouldBeEqualTo(_currentDate);
			}

			public class Target : IHaveCreateDate
			{
				public DateTime CreateDate { get; set; }
			}
		}
	}
}
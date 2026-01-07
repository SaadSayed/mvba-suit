using System;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore.Services;

using MvbaMapper;

using NUnit.Framework;

using Rhino.Mocks;

using StructureMap.AutoMocking;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Tests.Core.Common.Messaging
{
	[UsedImplicitly]
	public class MessageCreatorTests
	{
		[TestFixture]
		public class When_asked_to_map_message_header
		{
			private const string CreatedBy = "John";
			private const string DataObject = "bob";
			private const MessagePriority Priority = MessagePriority.GenerateDocumentInBackground;
			private const MessageSource Source = MessageSource.Enterprise;
			private const MessageTaskType TaskType = MessageTaskType.TransferDataFromSuitSystemToEnterprise;
			private readonly DateTime _date = new DateTime(2011, 3, 31);
			private MessageRequest _expected;
			private MessageCreator _messageCreator;
			private MessageRequest _result;
			private ISystemService _systemService;

			[SetUp]
			public void BeforeEachTest()
			{
				var mocker = new RhinoAutoMocker<MessageCreator>();
				_systemService = mocker.Get<ISystemService>();
				_messageCreator = mocker.ClassUnderTest;
			}

			[Test][Retry(2)]
			public void Given_non_default_parameters()
			{
				Test.Given(_messageCreator)
					.When(Asked_to_map_message_header)
					.With(Non_default_parameters)
					.Should(Map_the_values)
					.Verify();
			}

			private void Asked_to_map_message_header()
			{
				_result = _messageCreator.GetMessageHeader(CreatedBy, Priority, Source, TaskType, DataObject);
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<MessageRequest>();
				var result = mapperTester.Verify(_result, _expected);
				result.IsValid.ShouldBeTrue(result.ToString());
			}

			private void Non_default_parameters()
			{
				_systemService.Expect(x => x.CurrentDateTime).Return(_date);
				_expected = new MessageRequest
				{
					CreatedBy = CreatedBy,
					Priority = (int)Priority,
					SourceSystem = (int)Source,
					TaskType = (int)TaskType,
					TypeOfData = DataObject.GetType().AssemblyQualifiedName,
					TimeStamp = _date
				};
			}
		}
	}
}
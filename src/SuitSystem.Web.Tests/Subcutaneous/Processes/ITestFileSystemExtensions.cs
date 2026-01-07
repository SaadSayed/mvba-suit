using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

using FluentAssert;


using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.Enterprise.Messages;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes
{
	public static class ITestFileSystemExtensions
	{
		public static IList<MessageRequest> GetMessages(int expectedNumber)
		{
			var ravenDbMessageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
            var messages = ravenDbMessageRepository.GetNextIgnoreRunAfter(MessagePriority.GenerateDocumentInBackground).ToList();
			var stopwatch = new Stopwatch();
			stopwatch.Start();
			while (messages.Count < expectedNumber && stopwatch.Elapsed.TotalSeconds < 15)
			{
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(100));
				messages = ravenDbMessageRepository.GetNextIgnoreRunAfter(MessagePriority.GenerateDocumentInBackground).ToList();
			}
			return messages;
		}

// ReSharper disable once UnusedParameter.Local
		private static string UpdateTheTestData(string path, string data)
		{
            if (EnvironmentExtensions.IsProgrammerBox())
            {
                // var appBase = SuitSystem.Core.Extensions.MediatorExtensions.GetApplicationConfigurationSetting(IoCUtility.GetInstance<MediatR.IMediator>(), SuitSystem.Core.Common.Constants.ApplicationConfigurationKeys.SuitSystem.AppBase);
                // path = Path.Combine(appBase, @"src\SuitSystem.Tests.Slow", path);    // <<-- uncomment these lines and re-run the broken test
                // File.WriteAllLines(path, data.GetComparableLines());                 // <<-- to update the test data
            }

            // ********** READ: after you run the test diff EVERY changed json file to make sure the change is valid
            return path;
		}

		public static T VerifyDataMessageContent<T>(string path)
			where T : IXpertdocTemplateData
		{
			var messages = GetMessages(1);
			var dataFilePath = messages.Single().Data;
			var data = IoCUtility.GetInstance<IFileSystemService>().ReadAllText(dataFilePath);
			path = UpdateTheTestData(path, data);
			var actualLines = data.GetComparableLines();
// ReSharper disable once AssignNullToNotNullAttribute
			var fullPath = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), "../..", path);

			var expectedLines = File.ReadAllLines(fullPath);
			for (var i = 0; i < actualLines.Length; i++)
			{
				var i1 = i;
                var expectedLine = expectedLines[i1];
                var actualLine = actualLines[i1];
                if (expectedLine == actualLine)
                {
                    continue;
                }
                actualLine.ShouldBeEqualTo(expectedLine, () => "in file " + Path.GetFullPath(path) + " at line " + (1 + i1) + ": expected '" + expectedLine + "' but was '" + actualLine + "'");
			}

			var xpertdocTemplateData = JsonReaderWriter.DeserializeFromJsonString<T>(data);
			if (EnvironmentExtensions.IsProgrammerBox())
			{
				var baseDir = Path.GetDirectoryName(SuitSystem.Core.Utilities.PathUtility.SuitSystemWeb);
				// ReSharper disable once AssignNullToNotNullAttribute
				var template = Directory.EnumerateFiles(baseDir, "*SubTemplate.dll", SearchOption.AllDirectories).First();
				var templateDir = Path.GetDirectoryName(template);
				// ReSharper disable once AssignNullToNotNullAttribute
				xpertdocTemplateData.TemplateDllPath = Path.Combine(templateDir, xpertdocTemplateData.TemplateDllPath);
				var generator = IoCUtility.GetInstance<DocumentGenerationMessageHandler>();
				var result = generator.GenerateDocument(xpertdocTemplateData);
				Assert.That(result.Item2.HasWarnings, Is.False, result.ToString());
				Assert.That(result.Item2.HasErrors, Is.False, result.ToString());
			}

			return xpertdocTemplateData;
		}

		public static void VerifyDataMessageContentWhereMultipleMessagesExist(string path, DocumentType documentType)
		{
			var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
			var templateClassName = "TemplateClassName\": \"" + documentType.TemplateClassName + "\"";
			var messages = GetMessages(1);
			var existing = messages.Where(x => fileSystemService.FileExists(x.Data)).ToList();
			var content = existing.Select(x => fileSystemService.ReadAllText(x.Data)).ToList();
			var matchingData = content.Where(x => x.Contains(templateClassName)).ToArray();
			if (matchingData.Length == 0)
			{
				Assert.Fail(path + " file was not generated");
			}
			if (matchingData.Length > 1)
			{
				Assert.Fail(path + " file was generated multiple times");
			}
		    var matchingIndex = content
                .Select((x, i) => new {x,i})
                .Where(x => x.x.Contains(templateClassName))
                .Select(x => x.i)
                .Single();
            IoCUtility.GetInstance<IRavenDbSaveService>().Delete(messages[matchingIndex]);
			var data = matchingData.Single();
			var partialPath = UpdateTheTestData(path, data);

			var actualLines = data.GetComparableLines();
// ReSharper disable once AssignNullToNotNullAttribute
			var fullPath = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), @"..\..", partialPath);

			var expectedLines = File.ReadAllLines(fullPath);
			for (var i = 0; i < actualLines.Length; i++)
			{
				var i1 = i;
                var expectedLine = expectedLines[i1];
                var actualLine = actualLines[i1];
                if (expectedLine == actualLine)
                {
                    continue;
                }
				actualLine.ShouldBeEqualTo(expectedLine, () => "in file " + Path.GetFullPath(path) + " at line " + (1 + i1) + ": expected '" + expectedLine + "' but was '" + actualLine + "'");
			}
		}

        // ReSharper disable once UnusedParameter.Global
        public static void VerifyLastActionMessages(IEnumerable<LastAction> expectedLastActionsToTest = null)
		{
		}
	}
}
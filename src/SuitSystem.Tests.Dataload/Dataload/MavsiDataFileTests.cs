using System.IO;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Utilities;

namespace SuitSystem.Tests.Dataload.Dataload
{
    [UsedImplicitly]
    public class MavsiDataFileTests
    {
        [TestFixture]
        public class MavsiCurrentDataFileTests
        {
            [Test][Retry(2)]
            public void Should_be_able_to_ValidateColumns()
            {
                var dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "Mavsi");
                var lineNumber = 1;
                // ReSharper disable once AssignNullToNotNullAttribute
                foreach (var line in File.ReadLines(Path.Combine(dataDir, "LAWCAR")))
                {
                    var dataloadLine = new DataloadFileLine(line, lineNumber, MavsiCurrentDataColumn.GetField);
                    lineNumber++;
                    var result = MavsiCurrentDataColumn.VerifyColumns(dataloadLine);
                    result.IsValid.ShouldBeTrue(() => result.ToString());
                }
            }
        }
        [TestFixture]
        public class MavsiDelinquentDataFileTests
        {
            [Test][Retry(2)]
            public void Should_be_able_to_ValidateColumns()
            {
                var dataDir = PathUtility.TryFindSubDir(PathUtility.AppBase, "Mavsi");
                var lineNumber = 1;
                // ReSharper disable once AssignNullToNotNullAttribute
                foreach (var line in File.ReadLines(Path.Combine(dataDir, "LAWDAR")))
                {
                    var dataloadLine = new DataloadFileLine(line, lineNumber, MavsiDelinquentDataColumn.GetField);
                    lineNumber++;
                    var result = MavsiDelinquentDataColumn.VerifyColumns(dataloadLine);
                    result.IsValid.ShouldBeTrue(() => result.ToString());
                }
            }
        }
    }
}
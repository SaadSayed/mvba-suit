using System;

using FluentAssert;

using SuitSystem.Core;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public abstract class SubcutaneousWrapperBase
	{
		// ReSharper disable once MemberCanBeMadeStatic.Global
		public SubcutaneousWorkingSetListWrapper GotoMyWorkingSets()
		{
			return new SubcutaneousWorkingSetListWrapper();
		}

		protected static void WriteToConsole(string text)
		{
			var commandLine = Environment.CommandLine;
			if (commandLine.Contains("JetBrains.ReSharper.TaskRunner"))
			{
				// only display the output if the test was run in Visual Studio
				Console.WriteLine(text);
			}
		}

		protected static void VerifySuccess(Alert alert, string descriptionOfActionThatCausedRedirect)
		{
			WriteToConsole("result of " + descriptionOfActionThatCausedRedirect + ": " + alert.Text);
			if (alert.IsError())
			{
				alert.IsSuccess().ShouldBeTrue();
			}
		}
	}
}
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

using FluentBrowserAutomation;

using Raven.Client.Documents;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyCaseNewPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		public string CaseNumber { get; set; }

		public BankruptcyCaseNewPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BankruptcyCaseNewPageWrapper FillMinimalFields()
		{
			if (CaseNumber is null)
			{
				var random = new Random();
				CaseNumber = random.Next(10, 100) + "-" + random.Next(100000).ToString().PadLeft(5, '0');
			}
			this.UiState("enter required bankruptcy case fields",
				x => new TextBoxWithBankruptcyCaseNumberMaskAndLabelWrapper(x, "Case Number:").SetTo(CaseNumber),
				x => x.WaitUntil(y =>
				{
					y.InputWithLabel("Court State:").SetTo("Texas");
					return y.DropDownListWithLabel("Court District:").Options.Count() > 1;
				}, errorMessage:"select Texas, wait for district to populate"),
				x => x.WaitUntil(y =>
				{
					y.DropDownListWithLabel("Court District:").SetTo("Eastern");
					return y.DropDownListWithLabel("Court Division:").Options.Count() > 1;
				}, errorMessage:"select Eastern district, wait for division to populate"),
				x => x.InputWithLabel("Court Division:").SetTo("Beaumont"),
				x => x.InputWithLabel("Date Filed:").SetTo("04/11/2013"),
				x => x.InputWithLabel("Chapter:").SetTo("Chapter 7")
				);
			return this;
		}

		private static string ReadPacerDataFile(string fileNameWithoutPath)
		{
			var partialPath = Path.Combine(@"Core\PacerData", fileNameWithoutPath + ".txt");
			// ReSharper disable once AssignNullToNotNullAttribute
			var fullPath = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).AbsolutePath), partialPath);
			var text = File.ReadAllText(fullPath);
			return text;
		}

		public BankruptcyCaseNewPageWrapper FillPacerData()
		{

			var random = new Random();
			CaseNumber = random.Next(10, 100) + "-" + random.Next(100000).ToString().PadLeft(5, '0');
			var pacerData = ReadPacerDataFile("Bonnie White").Replace('\t', ' ');
			var trusteeIndex = pacerData.IndexOf("Trustee", StringComparison.CurrentCulture);
			pacerData = pacerData.Substring(0, trusteeIndex);
			this.UiState("enter pacer data, date filed and case number",
				x => x.InputWithLabel("PACER Summary:").SetTo(pacerData),
				x => x.WaitForSpinnerToHide(),
				x => x.WaitUntil(y => y.InputWithLabel("Date Filed:").HasTextValue("08/02/2010"), errorMessage:"wait for date filed to be populated"),
				x => new TextBoxWithBankruptcyCaseNumberMaskAndLabelWrapper(x,"Case Number:").SetTo(CaseNumber));
			return this;
		}

		public BankruptcyCaseNewPageWrapper FillPacerDataByKeyboardPaste()
		{
			var random = new Random();
			this.UiState("enter pacer data, date filed and case number",
				x => x.TextBoxWithId("pacerSummary").KeyboardPaste(),
				x => x.TextBoxWithId("pacerSummary").Tab(),
				x => x.WaitUntil(y => y.InputWithLabel("Date Filed:").HasTextValue("08/02/2010"), errorMessage:"Wait for date filed to be populated"),
				x => new TextBoxWithBankruptcyCaseNumberMaskAndLabelWrapper(x,"Case Number:").SetTo(random.Next(10, 100) + "-" + random.Next(100000).ToString().PadLeft(5, '0')));
			return this;
		}

//		public BankruptcyCaseNewPageWrapper FillPacerDataByRightClickPaste()
//		{
//			var pacerData = PacerDataReader.ReadPacerDataFile(PacerDataFileNames.BonnieWhite).Replace('\t', ' ');
//			var trusteeIndex = pacerData.IndexOf("Trustee");
//			pacerData = pacerData.Substring(0, trusteeIndex);
//			this.UiState(
//				x => x.TextBoxWithId("pacerSummary").MousePaste(pacerData),
//				x => x.WaitUntil(y => y.InputWithLabel("Date Filed:").HasTextValue("8/2/2010")),
//				x => new TextBoxWithBankruptcyCaseNumberMaskAndLabelWrapper(x,"Case Number:").SetTo("12-" + new Random().Next(100000).ToString().PadLeft(5, '0'))
//				);
//			return this;
//		}

		public BankruptcyCaseEditPageWrapper SaveWithPacerData()
		{
			this.UiState("create bankruptcy case with pacer data",
				x => x.ButtonWithText("Save").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => !(y.get_save_success_message_angular<BankruptcyCase>() is null), errorMessage:"wait for success message")
				);

			WaitForBankruptcyIndexToUpdate();

			return new BankruptcyCaseEditPageWrapper(this);
		}

		public BankruptcyCaseEditPageWrapper SaveWithoutPacerData()
		{
			this.UiState("create bankruptcy case manually",
				x => x.ButtonWithText("Save").ClickAndWaitForAngular(),
				x => x.get_save_success_message_angular<BankruptcyCase>()
				);

			WaitForBankruptcyIndexToUpdate();

			return new BankruptcyCaseEditPageWrapper(this);
		}

		private static void WaitForBankruptcyIndexToUpdate()
		{
			new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(2));

			using (var session = IoCUtility.GetInstance<IRavenDbRepository>().OpenSessionForQuery)
            {
                _ = session.Query<RavenBankruptcyCase>(nameof(BankruptcyCaseSearchIndex))
                    .Customize(x => x.WaitForNonStaleResults(TimeSpan.FromMinutes(1)))
                    .Search(x => x.CaseNumber, "13-31231")
                    .FirstOrDefault();
            }
		}
	}
}
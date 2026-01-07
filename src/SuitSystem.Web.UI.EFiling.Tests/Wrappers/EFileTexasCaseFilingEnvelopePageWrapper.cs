using System;
using System.Linq;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;

using OpenQA.Selenium.Support.Extensions;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.EFiling.Tests.Wrappers
{
	public sealed class EFileTexasCaseFilingEnvelopePageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public EFileTexasCaseFilingEnvelopePageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public EFileTexasCaseFilingEnvelopePageWrapper AddAttachment(string path)
		{
			this.UiState(x =>
			{
				x.WaitUntil(y => y.SpansWithClassName("fileinput-button").First().IsVisible().IsTrue, errorMessage:"wait for Add Attachment button to be visible");
				x.Browser.ExecuteJavaScript<bool>("$('#eFileTexasDocumentFilingId').val($('.addAttachment').data('efiletexasdocumentfilingid'));$('#eFileTexasDocumentType').val($('.addAttachment').data('efiletexasdocumenttype'));return true;");
				x.InputWithClassName("addAttachment").SetTo(path);
			});
			return this;
		}

		public EFileTexasCaseFilingEnvelopePageWrapper AddLeadDocument(string path)
		{
			this.UiState(
				x => x.InputWithId("leadDocument").SetTo(path),
				x => x.WaitUntil(y => y.DropDownListWithId("legalDocument").IsVisible().IsTrue, errorMessage:"wait for document type to show"));
			return this;
		}

		public EFileTexasCaseFilingEnvelopePageWrapper CreateNewFilingEnvelope()
		{
			this.UiState(x => x.LinkWithText("Create New Filing Envelope").ClickAndWaitForAngular());
			return this;
		}

		public EFileTexasCaseFilingEnvelopePageWrapper DeleteEnvelope()
		{
			this.UiState(x => Controls.Delete(x).Click(),
				x => new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes(),
				x => x.get_success_message_angular("Filing was successfully deleted."));
			return this;
		}

		public EFileTexasCaseFilingEnvelopePageWrapper DeleteFiling()
		{
			this.UiState(x =>
			{
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000));
				Controls.DeleteFiling(x).Click();
				x.ButtonWithText("Yes").ClickAndWaitForAngular();
				x.get_success_message_angular("Filing was successfully deleted.");
			});
			return this;
		}

		public EFileTexasCaseFilingEnvelopePageWrapper List()
		{
			return this;
		}

		public SuitCaseDetailPageWrapper ReturnToCase()
		{
			this.UiState(x => Controls.ReturnToCase(x).Click());
			return new SuitCaseDetailPageWrapper(this);
		}

		public EFileTexasCaseFilingEnvelopePageWrapper SelectDocument(string documentType)
		{
			this.UiState(x => x.SetDropDownListWithIdTo("legalDocument", documentType));
			return this;
		}

		public EFileTexasCaseFilingEnvelopePageWrapper SelectAttorney(string attorney)
		{
			this.UiState(x => x.SetDropDownListWithIdTo("filingAttorney",attorney));
			return this;
		}

		public EFileTexasCaseFilingEnvelopePageWrapper UploadLeadDocument()
		{
			this.UiState(x => x.NavigationControlWithText("UploadFile Lead Document").ClickAndWaitForAngular());
			return this;
		}

		public EFileTexasCaseFilingEnvelopePageWrapper UploadSupportingDocuments()
		{
			this.UiState(x => x.NavigationControlWithText("UploadFile Supporting Documents").ClickAndWaitForAngular());
			return this;
		}

		public EFileTexasCaseFilingEnvelopePageWrapper VerifyLeadDocument(string leadDocumentName)
		{
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => x.DivWithId("leadDocumentName").Text().Contains(leadDocumentName).ShouldBeTrue());
			return this;
		}

		public EFileTexasCaseFilingEnvelopePageWrapper VerifyLeadDocumentAndAttachment()
		{
			this.UiState("wait for table to display", x => x.WaitUntil(y => y.TableWithId("tblFilesUploaded").IsVisible().IsTrue));
			string firstRowFirstCell = null;
			this.UiState(x => x.WaitUntil(y =>
			{
				try
				{
					return y.TableWithId("tblFilesUploaded").Rows().Any();
				}
				catch
				{
					return false;
				}
			}));
			this.UiState(x => x.WaitUntil(y =>
			{
			    try
			    {
                    var rowWrappers = x.TableWithId("tblFilesUploaded").Rows().ToList();
                    return rowWrappers.Count == 3;
			    }
			    catch
			    {
			        return false;
			    }
			}, errorMessage:"wait for table to have 3 rows", secondsToWait:30));
			this.UiState(x => x.WaitUntil(y =>
			{
			    try
			    {
                    var rowWrappers = x.TableWithId("tblFilesUploaded").Rows().ToList();
                    firstRowFirstCell = rowWrappers.First().CellValues().First();
                    return firstRowFirstCell.Contains(EFileTexasDocumentType.Attachment.Description);
			    }
			    catch
			    {
			        return false;
			    }
			}, errorMessage:"wait for file data to display", secondsToWait:30));
			this.UiState("verify lead document exists", x => firstRowFirstCell.Contains(EFileTexasDocumentType.LeadDocument.Description).ShouldBeTrue());
			this.UiState("verify attachment exists", x => firstRowFirstCell.Contains(EFileTexasDocumentType.Attachment.Description).ShouldBeTrue());
			return this;
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper Delete(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnDelete"));
            }
            public static AngularNavigationControlWrapper DeleteFiling(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Delete Filing"));
            }
            public static AngularNavigationControlWrapper ReturnToCase(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnReturnToCase"));
            }
        }
	}
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Validators;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Tests.Core.Extensions;
using SuitSystem.Web.UI.Tests.Extensions;
using SuitSystem.Web.UI.Tests.Pages.Reference.Suit;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Defendant
{
	[UsedImplicitly]
	public class DefendantNewPageTests
	{
		[TestFixture]
		public class Happy_path : BrowserTestBase
		{
			private IBrowserContext _browserContext;

			[Test][Retry(2)]
			public void Given__Cancel__is_clicked()
			{
				Test.Static()
					.When(the_test_completes)
					.With(start_on_the_Defendant_New_page)
					.With(enter_a_name)
					.With(click__Cancel_ReturnToCase__)
					.With(click_the__Confirm__button)
					.Should(be_on_the_Case_Detail_page)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given__Return_To_Case__is_clicked()
			{
				Test.Static()
					.When(the_test_completes)
					.With(start_on_the_Defendant_New_page)
					.With(click__Return_To_Case__)
					.Should(be_on_the_Case_Detail_page)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given__Save__is_clicked_for_saving_2_defendants()
			{
				Test.Static()
					.When(the_test_completes)
					.With(start_on_the_Defendant_New_page)
					.With(set_the_Defendant_name_to_Bob)
					.With(click_the__Save__button)
					.With(click__Add_New__)
					.With(set_the_Defendant_name_to_John)
					.With(click_the__Save__button)
					.Should(get_a_save_Defendant_success_message)
					.Should(be_on_the_Defendant_Edit_page)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_the__Save__button_is_clicked()
			{
				Test.Static()
					.When(the_test_completes)
					.With(start_on_the_Defendant_New_page)
					.With(set_the_Defendant_name_to_Bob)
					.With(click_the__Save__button)
					.Should(get_a_save_Defendant_success_message)
					.Should(be_on_the_Defendant_Edit_page)
					.Verify();
			}

			protected override void BeforeEachTest()
			{
				_browserContext = Start.GetBrowserContext();
			}

			private void be_on_the_Case_Detail_page()
			{
				_browserContext.is_on_Detail_page<Core.Domain.Case>();
			}

			private void be_on_the_Defendant_Edit_page()
			{
				_browserContext.is_on_Edit_page<Core.Domain.Defendant>();
			}

			private void click__Add_New__()
			{
				_browserContext.NavigationControlWithText(" New").ClickAndWaitForAngular();
				_browserContext.WaitForPendingRequests();
				_browserContext.WaitForSpinnerToHide();
			}

			private void click__Cancel_ReturnToCase__()
			{
				_browserContext.NavigationControlWithText(" Case").ClickAndWaitForAngular();
				_browserContext.WaitUntil(y => y.DivWithId("unSavedChanges").IsVisible().IsTrue, errorMessage:"wait for confirm dialog");
			}

			public void click__Return_To_Case__()
			{
				_browserContext.NavigationControlWithText(" Case").ClickAndWaitForAngular();
			}

			private void click_the__Confirm__button()
			{
				_browserContext.NavigationControlWithText("Yes").ClickAndWaitForAngular();
			}

			public void click_the__Save__button()
			{
				_browserContext.ButtonWithId("btnSave").ClickAndWaitForAngular();
			}

			private void enter_a_name()
			{
				_browserContext.InputWithId("name").SetTo("Cooper Anderson");
				_browserContext.InputWithId("alias").Focus();
			}

			private void get_a_save_Defendant_success_message()
			{
				_browserContext.get_save_success_message_angular<Core.Domain.Defendant>();
			}

			private void set_the_Defendant_name_to_Bob()
			{
				_browserContext.InputWithLabel("Name: ").SetTo("Bob D " + DateTime.Today.DayOfWeek).Blur();
				_browserContext.WaitUntil(y => y.TextBoxWithLabel("Middle:").HasTextValue("D"));
			}

			private void set_the_Defendant_name_to_John()
			{
				_browserContext.InputWithLabel("Name: ").SetTo("John D " + DateTime.Today.DayOfWeek).Blur();
				_browserContext.WaitUntil(y => y.TextBoxWithLabel("Middle:").HasTextValue("D"));
			}

			private static void start_on_the_Defendant_New_page()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewDefendant();
			}

			private static void the_test_completes()
			{
			}
		}

		[TestFixture]
		public class When_a_Common_Defendant_is_selected : BrowserTestBase
		{
			private CommonDefendant[] _commonDefendants;

			[Test][Retry(2)]
			public void Given_a_common_defendant_that_does_not_have_addresses__Should_not_end_up_with_Defendant_in_a_changed_state_after_Save()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.DropDownListWithLabel("Common Defendant:").Select("Internal Revenue Service", false),
						x => x.WaitUntil(y => !x.InputWithLabel("Name:").HasTextValue(""), errorMessage:"choose common defendant IRS  wait for name to populate")
					)
					.Save()
					.BackToCase(); // if this fails, js changed some state after the page reloaded
			}

			[Test][Retry(2)]
			public void Should_populate_and_show_or_hide_the_correct_fields_based_on_the_common_defendant_values()
			{
				_commonDefendants = _commonDefendants ?? Start.GetBrowserContext()
					.GetAllCommonDefendants()
					.Where(x => x.Capacity.ShouldBeAvailableForThisCase(new RavenSuitCase
					                                                    {
						                                                    SuitType = SuitType.Suit.Key
					                                                    }))
					.GroupBy(x=>x.Name)
					.Select(x => x.RandomOrDefault())
					.GroupBy(x=>x.DefendantType)
					.Select(x=>x.Where(y=>y.DefendantType != SuitDefendantType.Individual || y.Name.Contains("Corporation") == false && !y.Name.Contains("SEE")).RandomOrDefault())
					.OrderBy(x => x.DefendantType.Key)
					.ToArray();

				var editCasePageWrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save();
				var defendantPageWrapper = editCasePageWrapper
					.ReturnToCaseDetail()
					.NewDefendant();
				foreach (var commonDefendant in _commonDefendants)
				{
// ReSharper disable once RedundantLogicalConditionalExpressionOperand
					var defendant = commonDefendant;
					var rules = ConvertToSuitCaseDefendantModel.SetDefendantRules(defendant.DefendantType, defendant.Capacity, defendant.ServiceType);
					try
					{
						defendantPageWrapper
							.UiState(
								x => x.WaitUntil(y =>
									{
										y.DropDownListWithLabel("Common Defendant:").Select(defendant.Description, false);
										return x.InputWithLabel("Name:").HasTextValue(defendant.Name);
									},
									errorMessage:"choose common defendant " + defendant.Description + ", wait for name to populate"),
								x => x.InputWithLabel("Name:").ShouldBeEqualTo(defendant.Name),
								x => x.InputWithLabel("Additional Defendant Information:").ShouldBeEqualTo(defendant.Information),
								x => x.InputWithLabel("Defendant Type:").SelectedOptionShouldBeEqualTo(defendant.DefendantType.Description),
								x => x.InputWithLabel("Capacity:").SelectedOptionShouldBeEqualTo(defendant.Capacity.Description),
								x => SuitDefendantNewPageWrapper.Controls.Case(x).ShouldBeVisible(),
								x => SuitDefendantNewPageWrapper.Controls.Delete(x).ShouldNotBeVisible(),
								x => SuitDefendantNewPageWrapper.Controls.Next(x).ShouldNotBeVisible(),
								x => SuitDefendantNewPageWrapper.Controls.Previous(x).ShouldNotBeVisible(),
								x => SuitDefendantNewPageWrapper.Controls.AddAnswer(x).ShouldNotBeVisible(),
								x => SuitDefendantNewPageWrapper.Controls.New(x).ShouldNotBeVisible(),
								x => SuitDefendantNewPageWrapper.Controls.Reactivate(x).ShouldNotBeVisible(),
								x => SuitDefendantNewPageWrapper.Controls.Deactivate(x).ShouldNotBeVisible(),
								x => SuitDefendantNewPageWrapper.Controls.Save(x).ShouldBeVisible()
							);
						if (rules.IsFederalGovernment)
						{
							defendantPageWrapper.UiState(x =>
								x.InputWithId("alias").ShouldNotBeVisible()
							);
						}
						else
						{
							defendantPageWrapper.UiState(x =>
								x.InputWithLabel("Alias:").ShouldBeEqualTo(defendant.Alias ?? "")
							);
						}


						if (rules.IsLienholder)
						{
							defendantPageWrapper.UiState(x =>
								x.InputWithLabel("Lien Reference:").ShouldBeEqualTo(defendant.LienReference)
							);
						}
						else
						{
							defendantPageWrapper.UiState(x =>
								x.InputWithId("lienReference").ShouldNotBeVisible()
							);
						}
						if (rules.HasCorporateInformation)
						{
							defendantPageWrapper.UiState(
								x => x.InputWithLabel("Status:").SelectedOptionShouldBeEqualTo(defendant.BusinessStatus.OrDefault().Description)
							);
                            if (!(defendant.BusinessState is null))
                            {
                                defendantPageWrapper.UiState(
                                    x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo(defendant.BusinessState?.Description)
                                );
                            }
                        }
						else
						{
							defendantPageWrapper.UiState(
								x => x.InputWithId("businessStatus").ShouldNotBeVisible(),
								x => x.InputWithId("businessIncorporationState").ShouldNotBeVisible()
							);
						}

						if (!rules.IsIndividual && !rules.IsFederalGovernment)
						{
							defendantPageWrapper.UiState(x =>
								x.InputWithLabel("Common Service Party:").ShouldBeVisible()
							);
						}
						else
						{
							defendantPageWrapper.UiState(x =>
								x.InputWithId("commonServicePartyId").ShouldNotBeVisible()
							);
						}

						if (!rules.IsIndividual && !rules.IsFederalGovernment)
						{
							defendantPageWrapper.UiState(
								x => x.InputWithLabel("Service Party:").ShouldBeEqualTo(defendant.ServiceParty),
								x => x.InputWithLabel("Service Party Type:").SelectedOptionShouldBeEqualTo(defendant.ServicePartyType.Description)
							);
						}
						else
						{
							defendantPageWrapper.UiState(
								x => x.InputWithId("serviceParty").ShouldNotBeVisible(),
								x => x.InputWithId("servicePartyType").ShouldNotBeVisible()
							);
						}

						if (!rules.IsFederalGovernment)
						{
							defendantPageWrapper.UiState(x =>
								x.InputWithLabel("Service Type:").SelectedOptionShouldBeEqualTo(defendant.ServiceType.Description)
							);
						}
						else
						{
							defendantPageWrapper.UiState(x =>
								x.InputWithId("serviceType").ShouldNotBeVisible()
							);
						}
						if (rules.IsSecretaryOfState)
						{
							defendantPageWrapper.UiState(
                                // ReSharper disable once PossibleNullReferenceException
                                x => x.InputWithLabel("Secretary of State:").SelectedOptionShouldBeEqualTo(defendant.SecretaryOfStateType.Description)
							);
						}
						else
						{
							defendantPageWrapper.UiState(
								x => x.InputWithId("secretaryOfStateType").ShouldNotBeVisible()
							);
						}

						if (!rules.IsFederalGovernment)
						{
							var serviceAddressState = defendant.ServiceAddress.State;
							var serviceAddressCountryType = defendant.ServiceAddress.CountryType;
							defendantPageWrapper.UiState(
                                // ReSharper disable once PossibleNullReferenceException
                                x => AddressWrapper.Controls.ServiceAddressPrefix.CareOf(x).ShouldBeEqualTo(defendant.ServiceAddress.CareOf),
                                // ReSharper disable once PossibleNullReferenceException
                                x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeEqualTo(defendant.ServiceAddress.Street),
                                // ReSharper disable once PossibleNullReferenceException
                                x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldBeEqualTo(defendant.ServiceAddress.City),
								x =>
								{
									if (serviceAddressCountryType == Country.UnitedStates)
									{
                                        // ReSharper disable once PossibleNullReferenceException
                                        AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldBeEqualTo(defendant.ServiceAddress.County);
									}
									else
									{
										AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldNotBeVisible();
									}
								},
								x =>
								{
									if (State.GetAll().Where(y => y.IsState).Select(y => y.Country).Distinct().ToArray().Contains(serviceAddressCountryType))
									{
										AddressWrapper.Controls.ServiceAddressPrefix.State(x).SelectedOptionShouldBeEqualTo(!(serviceAddressState is null) ? serviceAddressState.Description : "Select");
									}
									else
									{
										AddressWrapper.Controls.ServiceAddressPrefix.State(x).ShouldNotBeVisible();
									}
								},
								x => AddressWrapper.Controls.ServiceAddressPrefix.CountryType(x).SelectedOptionShouldBeEqualTo(!(serviceAddressCountryType is null) ? serviceAddressCountryType.Description : Country.UnitedStates.Description),
								x =>
								{
									if (serviceAddressCountryType == Country.Other)
									{
                                        // ReSharper disable once PossibleNullReferenceException
                                        AddressWrapper.Controls.ServiceAddressPrefix.CountryName(x).ShouldBeEqualTo(defendant.ServiceAddress.CountryName);
									}
									else
									{
										AddressWrapper.Controls.ServiceAddressPrefix.CountryName(x).ShouldNotBeVisible();
									}
								},
								x =>
								{
									if (serviceAddressCountryType == Country.UnitedStates)
									{
                                        // ReSharper disable once PossibleNullReferenceException
                                        AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldBeEqualTo(defendant.ServiceAddress.ZipCode);
										AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldBeEqualTo(defendant.ServiceAddress.ZipPlus);
										AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldNotBeVisible();
									}
									else if (State.GetAll().Where(y => y.IsState).Any(y => y.Country == serviceAddressCountryType && y.Country != Country.UnitedStates))
									{
                                        // ReSharper disable once PossibleNullReferenceException
                                        AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldBeEqualTo(defendant.ServiceAddress.PostalCode);
										AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldNotBeVisible();
										AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldNotBeVisible();
									}
								}
							);
							if (!(defendant.MailingAddress?.CountryType?.CountryCode is null) && defendant.MailingAddress.CountryType.CountryCode == Country.UnitedStates.CountryCode && !string.IsNullOrEmpty(defendant.MailingAddress.Street))
							{
								var mailingAddressCountryType = defendant.MailingAddress.CountryType;
								defendantPageWrapper.UiState(
									x => x.InputWithId("addMailingAddress").ShouldNotBeVisible(),
                                    // ReSharper disable once PossibleNullReferenceException
                                    x => AddressWrapper.Controls.MailingAddressPrefix.CareOf(x).ShouldBeEqualTo(defendant.MailingAddress.CareOf),
                                    // ReSharper disable once PossibleNullReferenceException
                                    x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldBeEqualTo(defendant.MailingAddress.Street),
                                    // ReSharper disable once PossibleNullReferenceException
                                    x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldBeEqualTo(defendant.MailingAddress.City),
                                    // ReSharper disable once PossibleNullReferenceException
                                    x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SelectedOptionShouldBeEqualTo(!(defendant.MailingAddress.State is null) ? defendant.MailingAddress.State.Description : "Select"),
									x => AddressWrapper.Controls.MailingAddressPrefix.CountryType(x).SelectedOptionShouldBeEqualTo(!(mailingAddressCountryType is null) ? mailingAddressCountryType.Description : Country.UnitedStates.Description),
									x =>
									{
										if (mailingAddressCountryType == Country.Other)
										{
                                            // ReSharper disable once PossibleNullReferenceException
                                            AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldBeEqualTo(defendant.MailingAddress.CountryName);
										}
										else
										{
											AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldNotBeVisible();
										}
									},
									x =>
									{
										if (mailingAddressCountryType == Country.UnitedStates)
										{
                                            // ReSharper disable once PossibleNullReferenceException
                                            AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldBeEqualTo(defendant.MailingAddress.ZipCode);
											AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldBeEqualTo(defendant.MailingAddress.ZipPlus);
											AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).ShouldNotBeVisible();
										}
										else if (State.GetAll().Any(y => y.Country == mailingAddressCountryType && y.Country != Country.UnitedStates))
										{
                                            // ReSharper disable once PossibleNullReferenceException
                                            AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).ShouldBeEqualTo(defendant.MailingAddress.PostalCode);
											AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldNotBeVisible();
											AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldNotBeVisible();
										}
									}
								);
							}
							else
							{
								defendantPageWrapper.UiState(
									x => x.InputWithId("addMailingAddress").ShouldNotBeChecked()
								);
							}
						}
						else
						{
							defendantPageWrapper.UiState(
								x => AddressWrapper.Controls.ServiceAddressPrefix.CareOf(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.ServiceAddressPrefix.CountryType(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.ServiceAddressPrefix.CountryName(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldNotBeVisible()
							);
							defendantPageWrapper.UiState(
								x => AddressWrapper.Controls.MailingAddressPrefix.CareOf(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.MailingAddressPrefix.State(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.MailingAddressPrefix.CountryType(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
								x => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).ShouldNotBeVisible()
							);
						}

						if (!rules.IsFederalGovernment)
                        {
                            if (!(defendant.Phone is null))
                            {
                                var phone = defendant.Phone;
                                defendantPageWrapper.UiState(
                                    x => x.InputWithLabel("Phone:").SetTo(string.IsNullOrEmpty(phone.Number) ? phone.Number : phone.ToString().Replace(" ", "")),
                                    x => x.InputWithLabel("Extn:").SetTo(phone.Extension??"")
                                );
                                defendantPageWrapper.UiState(
                                    x => x.InputWithLabel("Phone:").ShouldBeEqualTo(string.IsNullOrEmpty(phone.Number) ? phone.Number : phone.ToString().Replace(" ", "")),
                                    x => x.InputWithLabel("Extn:").ShouldBeEqualTo(phone.Extension??"")
                                );
                            }
                        }
						else
						{
							defendantPageWrapper.UiState(
								x => x.InputWithId("phone_Number").ShouldNotBeVisible(),
								x => x.InputWithId("phone_Extension").ShouldNotBeVisible()
							);
						}
						defendantPageWrapper.Save().NewDefendant();
					}
					catch (WebDriverException)
					{
						Console.Error.WriteLine("WebDriverException");
					}
					catch (SocketException)
					{
						Console.Error.WriteLine("SocketException");
					}
					catch (Exception exception)
					{
						Console.WriteLine("With common defendant '" + commonDefendant.Description + "' -- " + exception);
						throw;
					}
				}
			}
		}

		[TestFixture]
		public class When_a_Common_Service_Party_is_selected : BrowserTestBase
		{
			private IList<CommonServiceParty> _commonServiceParties;

			[Test][Retry(2)]
			public void Should_populate_and_show_or_hide_the_correct_fields()
			{
				_commonServiceParties = _commonServiceParties ?? Start.GetBrowserContext()
					.GetAllCommonServiceParties()
					.Where(x => x.Description != CommonServicePartyPageTests.Description)
					.Where(x => x.Description != CommonServicePartyPageTests.Description2)
					.Shuffle()
					.ToArray();
				var serviceParty = _commonServiceParties.First();

				var editCasePageWrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save();
				var defendantPageWrapper = editCasePageWrapper.ReturnToCaseDetail().NewDefendant();

				try
				{
					var serviceAddress = serviceParty.ServiceAddress;
					var serviceAddressState = serviceAddress.State;
					var serviceAddressCountryType = serviceAddress.CountryType;
					defendantPageWrapper
						.UiState(
							x => x.InputWithLabel("Name:").SetTo("Corporation"),
							x => x.WaitUntil(y =>
							{
								y.InputWithLabel("Defendant Type:").SetTo(SuitDefendantType.Corporation.Description);
								return x.InputWithLabel("Common Service Party:").IsVisible().IsTrue;
							}, errorMessage:"choose defendant type " + SuitDefendantType.Corporation.Description + ", wait for common service party to show"),
							x => AddressWrapper.Controls.ServiceAddressPrefix.CountryType(x).SetTo(Country.UnitedStates.Description),
							x => x.WaitUntil(y =>
							{
								y.InputWithLabel("Common Service Party:").SetTo(serviceParty.Description);
								if (!string.IsNullOrEmpty(serviceParty.ServiceParty))
								{
									return x.InputWithLabel("Service Party:").HasTextValue(serviceParty.ServiceParty);
								}
								return AddressWrapper.Controls.ServiceAddressPrefix.Street(x).HasTextValue(serviceAddress.Street);
							}, errorMessage:"choose common service party " + serviceParty.Description + ", wait for service party to populate"),
							x => x.InputWithLabel("Service Party:").ShouldBeEqualTo(serviceParty.ServiceParty),
							x => x.InputWithLabel("Service Party Type:").SelectedOptionShouldBeEqualTo(serviceParty.ServicePartyType.Description),
							x => AddressWrapper.Controls.ServiceAddressPrefix.CareOf(x).ShouldBeEqualTo(serviceAddress.CareOf),
							x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeEqualTo(serviceAddress.Street),
							x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldBeEqualTo(serviceAddress.City),
							x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldBeEqualTo(serviceAddress.County),
							x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SelectedOptionShouldBeEqualTo(!(serviceAddressState is null) ? serviceAddressState.Description : "Select"),
							x => AddressWrapper.Controls.ServiceAddressPrefix.CountryType(x).SelectedOptionShouldBeEqualTo(!(serviceAddress.CountryType is null) ? serviceAddress.CountryType.Description : "Select"),
							x =>
							{
								if (serviceAddressCountryType == Country.UnitedStates)
								{
									AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldBeEqualTo(serviceAddress.ZipCode);
									AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldBeEqualTo(serviceAddress.ZipPlus);
									AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldNotBeVisible();
								}
                                // ReSharper disable once PossibleNullReferenceException
                                else if (!serviceAddressCountryType.IsSupportedByEFileTexas)
								{
									AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldNotBeVisible();
									AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldNotBeVisible();
									AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldNotBeVisible();
								}
								else if (State.GetAll().Any(y => y.Country == serviceAddressCountryType && y.Country != Country.UnitedStates))
								{
									AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldBeEqualTo(serviceAddress.PostalCode);
									AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldNotBeVisible();
									AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldNotBeVisible();
								}
							}
						);
				}
				catch
				{
					Console.WriteLine("With common defendant '" + serviceParty.Description + "'");
					throw;
				}
			}
		}

		[TestFixture]
		public class When_adding_an_Individual : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Changing_the_defendant_type_to_Individual__should_cause_the_name_parts_fields_to_be_populated()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Corporation"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur()
					)
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual")
					)
					.UiState(
						x => x.WaitUntil(y => y.TextBoxWithLabel("Middle:").HasTextValue("H")),
						x => x.InputWithLabel("First:").ShouldBeEqualTo("John"),
						x => x.InputWithLabel("Middle:").ShouldBeEqualTo("H"),
						x => x.InputWithLabel("Last:").ShouldBeEqualTo("Smith"),
						x => x.InputWithLabel("Suffix:").ShouldBeEqualTo("Jr")
					)
					.Save();
			}

			[Test][Retry(2)]
			public void Changing_the_first_name_field_to_a_value_that_is_not_in_the_name_field_should_get_an_error_message()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H")),
						x => x.InputWithLabel("First:").SetTo("Bob")
					)
					.Save(DefendantNameFieldMustContainTheFirstNameFieldContents.ErrorMessage, "add");
			}

			[Test][Retry(2)]
			public void Changing_the_last_name_field_to_a_value_that_is_not_in_the_name_field_should_NOT_get_an_error_message()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H")),
						x => x.InputWithLabel("Last:").SetTo("Bob")
					)
					.Save();
			}

			[Test][Retry(2)]
			public void Changing_the_middle_name_field_to_a_value_that_is_not_in_the_name_field_should_get_an_error_message()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H")),
						x => x.InputWithLabel("Middle:").SetTo("Bob")
					)
					.Save(DefendantNameFieldMustContainTheMiddleNameFieldContents.ErrorMessage, "add");
			}

			[Test][Retry(2)]
			public void Changing_the_name_field_should_cause_the_name_parts_fields_to_be_repopulated()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H"))
					)
					.UiState(
						x => x.InputWithLabel("Name:").SetTo("Davy Jones").Blur()
					)
					.UiState(
						x => x.InputWithLabel("First:").ShouldBeEqualTo("Davy"),
						x => x.InputWithLabel("Middle:").ShouldBeEqualTo(""),
						x => x.InputWithLabel("Last:").ShouldBeEqualTo("Jones"),
						x => x.InputWithLabel("Suffix:").ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Changing_the_name_suffix_field_to_a_value_that_is_not_in_the_name_field_should_get_an_error_message()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H")),
						x => x.InputWithLabel("Suffix:").SetTo("II")
					)
					.Save(DefendantNameFieldMustContainTheNameSuffixFieldContents.ErrorMessage, "add");
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_that_name_is_already_on_the_case__should_present_error_message()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H"))
					)
					.Save()
					.BackToCase()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H"))
					)
					.Save("Defendant with same Alias, Case, Information, Name, Service Address combination already exists", "add");
			}

			[Test][Retry(2)]
			public void Given_a_newly_created_defendant__should_be_able_to_add_a_new_answer()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields()
					.Save()
					.AddAnswer();
			}

			[Test][Retry(2)]
			public void Given_a_tract_exists__should_create_only_one_link_to_the_tract_in_the_db()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewTract()
					.FillMinimalFields()
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Corporation"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur()
					)
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual")
					)
					.UiState(
						x => x.WaitUntil(y => y.TextBoxWithLabel("Middle:").HasTextValue("H")),
						x => x.InputWithLabel("First:").ShouldBeEqualTo("John"),
						x => x.InputWithLabel("Middle:").ShouldBeEqualTo("H"),
						x => x.InputWithLabel("Last:").ShouldBeEqualTo("Smith"),
						x => x.InputWithLabel("Suffix:").ShouldBeEqualTo("Jr")
					)
					.Save()
					.UiState(
						x => x.WaitUntil(y =>
                        {
                            // ReSharper disable once PossibleInvalidOperationException
                            var defendantTractLinkCount = (int)IoCUtility.GetInstance<IRepository>().ExecuteScalar("select count(*) from [DefendantTract]");
							defendantTractLinkCount.ShouldBeEqualTo(1);
							return true;
						})
					);
			}

			[Test][Retry(2)]
			public void Given_name__John_H_Smith_Jr__is_entered__should_set_the_name_parts_fields()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H"))
					)
					.UiState(
						x => x.InputWithLabel("First:").ShouldBeEqualTo("John"),
						x => x.InputWithLabel("Middle:").ShouldBeEqualTo("H"),
						x => x.InputWithLabel("Last:").ShouldBeEqualTo("Smith"),
						x => x.InputWithLabel("Suffix:").ShouldBeEqualTo("Jr")
					);
			}

			[Test][Retry(2)]
			public void Given_name__Johnson_Controls_COMMA_Inc__is_entered__should_not_the_name_parts_fields()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("Johnson Controls, Inc").Blur(),
						x => x.InputWithLabel("Alias:").ShouldHaveFocus()
					)
					.UiState(
						x => x.InputWithLabel("First:").ShouldBeEqualTo(""),
						x => x.InputWithLabel("Middle:").ShouldBeEqualTo(""),
						x => x.InputWithLabel("Last:").ShouldBeEqualTo(""),
						x => x.InputWithLabel("Suffix:").ShouldBeEqualTo("")
					);
			}
		}

		[TestFixture]
		public class When_page_is_first_loaded : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_display_correct_fields_and_buttons()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState(
						x => x.InputWithLabel("Common Defendant:").ShouldBeVisible().SelectedOptionShouldBeEqualTo("Select"),
						x => x.InputWithLabel("First:").ShouldBeVisible().ShouldBeEmpty(),
						x => x.InputWithLabel("Middle:").ShouldBeVisible().ShouldBeEmpty(),
						x => x.InputWithLabel("Last:").ShouldBeVisible().ShouldBeEmpty(),
						x => x.InputWithLabel("Suffix:").ShouldBeVisible().ShouldBeEmpty(),
						x => x.InputWithLabel("Name:").ShouldBeVisible().ShouldBeEmpty(),
						x => x.InputWithLabel("Alias:").ShouldBeVisible().ShouldBeEmpty(),
						x => x.InputWithLabel("Additional Defendant Information:").ShouldBeVisible().ShouldBeEmpty(),
						x => x.InputWithLabel("Defendant Type:").ShouldBeVisible().SelectedOptionShouldBeEqualTo(SuitDefendantType.Individual.Description),
						x => x.InputWithLabel("Capacity:").ShouldBeVisible().SelectedOptionShouldBeEqualTo(Capacity.PersonalLiability.Description),
						x => x.InputWithLabel("Service Type:").ShouldBeVisible().SelectedOptionShouldBeEqualTo(ServiceType.PersonalService.Description),
						x => AddressWrapper.AddMailingAddress(x).ShouldBeVisible().ShouldNotBeChecked(),
						x => x.NavigationControlWithId("btnSave").ShouldBeVisible(),
						x => SuitDefendantNewPageWrapper.Controls.Case(x).ShouldBeVisible(),
						x => SuitDefendantNewPageWrapper.Controls.Delete(x).ShouldNotBeVisible(),
						x => SuitDefendantNewPageWrapper.Controls.Next(x).ShouldNotBeVisible(),
						x => SuitDefendantNewPageWrapper.Controls.Previous(x).ShouldNotBeVisible(),
						x => SuitDefendantNewPageWrapper.Controls.AddAnswer(x).ShouldNotBeVisible(),
						x => SuitDefendantNewPageWrapper.Controls.New(x).ShouldNotBeVisible(),
						x => SuitDefendantNewPageWrapper.Controls.Reactivate(x).ShouldNotBeVisible(),
						x => SuitDefendantNewPageWrapper.Controls.Deactivate(x).ShouldNotBeVisible()
					);
			}
		}
	}
}
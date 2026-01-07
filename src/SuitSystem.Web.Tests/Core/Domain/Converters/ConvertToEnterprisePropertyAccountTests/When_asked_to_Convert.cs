using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using MediatR;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Web.Tests.Subcutaneous;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Web.Tests.Core.Domain.Converters.ConvertToEnterprisePropertyAccountTests
{
    [TestFixture]
    public class When_asked_to_Convert : SubcutaneousIntegrationTestBase
    {
        private Jurisdiction _jurisdiction;
        private Subjurisdiction _nonClientSubjurisdictionWithSelectForProcessing;
        private Subjurisdiction _clientSubjurisdictionWithoutSelectForProcessing;
        private Subjurisdiction _clientSubjurisdictionWithSelectForProcessing;
        private Subjurisdiction _nonClientSubjurisdictionWithoutSelectForProcessing;
        private IMediator _mediator;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();

            _mediator = IoCUtility.GetInstance<IMediator>();
            var entityOptions = JurisdictionEntityType.GetAll().ToList();
            _jurisdiction = _mediator.TryGetJurisdiction("LX") ?? new Jurisdiction
            {
                JurisdictionCode = "LX",
                ContractLongName = "ln X",
                ContractSortName = "X",
                TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero,
                EntityType = entityOptions[new Random().Next(entityOptions.Count)],
                County = TestObjects.AnyCounty
            };
            var saveResult = _mediator.SaveToSqlServer(_jurisdiction);
            if (!saveResult.IsSuccess())
            {
                Assert.Fail(saveResult.Text);
            }

            _jurisdiction = _mediator.GetJurisdiction(_jurisdiction.Key);

            _nonClientSubjurisdictionWithSelectForProcessing = _mediator.TryGetSubjurisdiction(Subjurisdiction.CreateKey(_jurisdiction.Key, "X1")) ?? new Subjurisdiction
            {
                SubjurisdictionCode = "X1",
                Jurisdiction = _jurisdiction,
                IsClient = false,
                IsSelectForProcessing = true,
                ContractSortName = "X1",
                ContractShortName = "SN-X1",
                ContractLongName = "LN-X1",
                SuitName = "SuN-X1",
                SubjurisdictionType = SubjurisdictionType.County
            };
            _clientSubjurisdictionWithoutSelectForProcessing = _mediator.TryGetSubjurisdiction(Subjurisdiction.CreateKey(_jurisdiction.Key, "X2")) ?? new Subjurisdiction
            {
//					                                                   EnterpriseId = 1002,
                SubjurisdictionCode = "X2",
                Jurisdiction = _jurisdiction,
                IsClient = true,
                IsSelectForProcessing = false,
                ContractSortName = "X2",
                ContractShortName = "SN-X2",
                ContractLongName = "LN-X2",
                SuitName = "SuN-X2",
                SubjurisdictionType = SubjurisdictionType.AppraisalDistrict
            };
            _clientSubjurisdictionWithSelectForProcessing = _mediator.TryGetSubjurisdiction(Subjurisdiction.CreateKey(_jurisdiction.Key, "X3")) ?? new Subjurisdiction
            {
//					                                                EnterpriseId = 1003,
                SubjurisdictionCode = "X3",
                Jurisdiction = _jurisdiction,
                IsClient = true,
                IsSelectForProcessing = true,
                ContractSortName = "X3",
                ContractShortName = "SN-X3",
                ContractLongName = "LN-X3",
                SuitName = "SuN-X3",
                SubjurisdictionType = SubjurisdictionType.City
            };
            _nonClientSubjurisdictionWithoutSelectForProcessing = _mediator.TryGetSubjurisdiction(Subjurisdiction.CreateKey(_jurisdiction.Key, "X4")) ?? new Subjurisdiction
            {
//					                                                      EnterpriseId = 1004,
                SubjurisdictionCode = "X4",
                Jurisdiction = _jurisdiction,
                IsClient = false,
                IsSelectForProcessing = true,
                ContractSortName = "X4",
                ContractShortName = "SN-X4",
                ContractLongName = "LN-X4",
                SuitName = "SuN-X4",
                SubjurisdictionType = SubjurisdictionType.CollegeDistrict
            };
            saveResult = _mediator.SaveToSqlServer(_nonClientSubjurisdictionWithSelectForProcessing);
            if (!saveResult.IsSuccess())
            {
                Assert.Fail(saveResult.Text);
            }

            saveResult = _mediator.SaveToSqlServer(_clientSubjurisdictionWithSelectForProcessing);
            if (!saveResult.IsSuccess())
            {
                Assert.Fail(saveResult.Text);
            }

            saveResult = _mediator.SaveToSqlServer(_clientSubjurisdictionWithoutSelectForProcessing);
            if (!saveResult.IsSuccess())
            {
                Assert.Fail(saveResult.Text);
            }

            saveResult = _mediator.SaveToSqlServer(_nonClientSubjurisdictionWithoutSelectForProcessing);
            if (!saveResult.IsSuccess())
            {
                Assert.Fail(saveResult.Text);
            }
        }

        private Tuple<EnterprisePropertyAccount, Notification> Convert(PropertyAccount input)
        {
            return _mediator.Send(new ConvertToEnterprisePropertyAccount.Request(input, _mediator.GetSubjurisdictionCache())).Result;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private PropertyAccount CreatePropertyAccount(Subjurisdiction subjurisdiction)
        {
            var input = new PropertyAccount
            {
                JurisdictionKey = _jurisdiction.Key,
                PropertyType = PropertyAccountType.Real.Key,
                TaxRollOwner = new Owner
                {
                    Address = new Address
                    {
                        AddressType = InformationSource.TaxOffice.DatabaseKey
                    }
                },
                TaxRecords = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        SubjurisdictionKey = subjurisdiction.Key,
                        BaseTax = 1000
                    }
                }
            };
            return input;
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_History_CreateDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.History = new List<PropertyAccountHistory>
            {
                new PropertyAccountHistory
                {
                    CreateDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                }
            };
            var result = Convert(input);
            // ReSharper disable once AssignNullToNotNullAttribute
            result.Item1.History.First().CreateDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_History_CreateDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.History = new List<PropertyAccountHistory>
            {
                new PropertyAccountHistory
                {
                    CreateDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                }
            };
            var result = Convert(input);
            // ReSharper disable once AssignNullToNotNullAttribute
            result.Item1.History.First().CreateDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_History_CreateDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.History = new List<PropertyAccountHistory>
            {
                new PropertyAccountHistory
                {
                    CreateDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                }
            };
            var result = Convert(input);
            // ReSharper disable once AssignNullToNotNullAttribute
            result.Item1.History.First().CreateDate.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_History_DeletedDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.History = new List<PropertyAccountHistory>
            {
                new PropertyAccountHistory
                {
                    DeletedDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                }
            };
            var result = Convert(input);
            var propertyAccountHistory = result.Item1.History.First();
            Debug.Assert(!(propertyAccountHistory.DeletedDate is null));
            propertyAccountHistory.DeletedDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_History_DeletedDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.History = new List<PropertyAccountHistory>
            {
                new PropertyAccountHistory
                {
                    DeletedDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                }
            };
            var result = Convert(input);
            var propertyAccountHistory = result.Item1.History.First();
            Debug.Assert(!(propertyAccountHistory.DeletedDate is null));
            propertyAccountHistory.DeletedDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_History_DeletedDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.History = new List<PropertyAccountHistory>
            {
                new PropertyAccountHistory
                {
                    DeletedDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                }
            };
            var result = Convert(input);
            var propertyAccountHistory = result.Item1.History.First();
            Debug.Assert(!(propertyAccountHistory.DeletedDate is null));
            propertyAccountHistory.DeletedDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_History_TransactionDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.History = new List<PropertyAccountHistory>
            {
                new PropertyAccountHistory
                {
                    EventDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                }
            };
            var result = Convert(input);
            var propertyAccountHistory = result.Item1.History.First();
            Debug.Assert(!(propertyAccountHistory.EventDate is null));
            propertyAccountHistory.EventDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_History_TransactionDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.History = new List<PropertyAccountHistory>
            {
                new PropertyAccountHistory
                {
                    EventDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                }
            };
            var result = Convert(input);
            var propertyAccountHistory = result.Item1.History.First();
            Debug.Assert(!(propertyAccountHistory.EventDate is null));
            propertyAccountHistory.EventDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_History_TransactionDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.History = new List<PropertyAccountHistory>
            {
                new PropertyAccountHistory
                {
                    EventDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                }
            };
            var result = Convert(input);
            var propertyAccountHistory = result.Item1.History.First();
            Debug.Assert(!(propertyAccountHistory.EventDate is null));
            propertyAccountHistory.EventDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_TaxRecord_CurrentDueDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithSelectForProcessing);
            input.TaxRecords.First().CurrentDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            var taxRecord = result.Item1.TaxRecords.First();
            Debug.Assert(!(taxRecord.CurrentDueDate is null));
            taxRecord.CurrentDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_TaxRecord_CurrentDueDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithSelectForProcessing);
            input.TaxRecords.First().CurrentDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            var taxRecord = result.Item1.TaxRecords.First();
            Debug.Assert(!(taxRecord.CurrentDueDate is null));
            taxRecord.CurrentDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_TaxRecord_CurrentDueDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithSelectForProcessing);
            input.TaxRecords.First().CurrentDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            var taxRecord = result.Item1.TaxRecords.First();
            Debug.Assert(!(taxRecord.CurrentDueDate is null));
            taxRecord.CurrentDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_TaxRecord_DelinquencyDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithSelectForProcessing);
            input.TaxRecords.First().DelinquencyDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            var taxRecord = result.Item1.TaxRecords.First();
            Debug.Assert(!(taxRecord.DelinquencyDate is null));
            taxRecord.DelinquencyDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_TaxRecord_DelinquencyDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithSelectForProcessing);
            input.TaxRecords.First().DelinquencyDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            var taxRecord = result.Item1.TaxRecords.First();
            Debug.Assert(!(taxRecord.DelinquencyDate is null));
            taxRecord.DelinquencyDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_TaxRecord_DelinquencyDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithSelectForProcessing);
            input.TaxRecords.First().DelinquencyDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            var taxRecord = result.Item1.TaxRecords.First();
            Debug.Assert(!(taxRecord.DelinquencyDate is null));
            taxRecord.DelinquencyDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_TaxRecord_NextDueDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithSelectForProcessing);
            input.TaxRecords.First().NextDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            var taxRecord = result.Item1.TaxRecords.First();
            Debug.Assert(!(taxRecord.NextDueDate is null));
            taxRecord.NextDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_TaxRecord_NextDueDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithSelectForProcessing);
            input.TaxRecords.First().NextDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            var taxRecord = result.Item1.TaxRecords.First();
            Debug.Assert(!(taxRecord.NextDueDate is null));
            taxRecord.NextDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_a_TaxRecord_NextDueDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithSelectForProcessing);
            input.TaxRecords.First().NextDueDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            var taxRecord = result.Item1.TaxRecords.First();
            Debug.Assert(!(taxRecord.NextDueDate is null));
            taxRecord.NextDueDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_ClientJudgmentDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local), InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientJudgmentDate is null));
            result.Item1.ClientJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_ClientJudgmentDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified), InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientJudgmentDate is null));
            result.Item1.ClientJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_ClientJudgmentDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc), InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientJudgmentDate is null));
            result.Item1.ClientJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_ClientSitusAddress_EffectiveDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.EffectiveDate is null));
            result.Item1.ClientSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_ClientSitusAddress_EffectiveDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.EffectiveDate is null));
            result.Item1.ClientSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_ClientSitusAddress_EffectiveDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.EffectiveDate is null));
            result.Item1.ClientSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_ClientSitusAddress_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.ReturnDate is null));
            result.Item1.ClientSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_ClientSitusAddress_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.ReturnDate is null));
            result.Item1.ClientSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_ClientSitusAddress_ReturnDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.ReturnDate is null));
            result.Item1.ClientSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_ClientJudgmentDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local), InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientJudgmentDate is null));
            result.Item1.ClientJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_ClientJudgmentDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified), InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientJudgmentDate is null));
            result.Item1.ClientJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_ClientJudgmentDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc), InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientJudgmentDate is null));
            result.Item1.ClientJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_ClientSitusAddress_EffectiveDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.EffectiveDate is null));
            result.Item1.ClientSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_ClientSitusAddress_EffectiveDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.EffectiveDate is null));
            result.Item1.ClientSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_ClientSitusAddress_EffectiveDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.EffectiveDate is null));
            result.Item1.ClientSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_ClientSitusAddress_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.ReturnDate is null));
            result.Item1.ClientSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_ClientSitusAddress_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.ReturnDate is null));
            result.Item1.ClientSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_ClientSitusAddress_ReturnDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.ClientSitusAddress.ReturnDate is null));
            result.Item1.ClientSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_enterprise_with_ClientJudgmentDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local), InformationSource.TaxOffice);
            var result = Convert(input);
            Assert.That(!(result.Item1.ClientJudgmentDate is null));
            result.Item1.ClientJudgmentDate.ShouldBeEqualTo(input.ClientJudgmentDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_enterprise_with_ClientSitusAddress_EffectiveDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(input.ClientSitusAddress != null, "input.ClientSitusAddress != null");
            result.Item1.ClientSitusAddress.EffectiveDate.ShouldBeEqualTo(input.ClientSitusAddress.EffectiveDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_enterprise_with_ClientSitusAddress_ReturnDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(input.ClientSitusAddress != null, "input.ClientSitusAddress != null");
            result.Item1.ClientSitusAddress.ReturnDate.ShouldBeEqualTo(input.ClientSitusAddress.ReturnDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_enterprise_with_ClientJudgmentDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local), InformationSource.TaxOffice);
            var result = Convert(input);
            result.Item1.ClientJudgmentDate.ShouldNotBeNull();
            result.Item1.ClientJudgmentDate.ShouldBeEqualTo(input.ClientJudgmentDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_enterprise_with_ClientSitusAddress_EffectiveDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(input.ClientSitusAddress != null, "input.ClientSitusAddress != null");
            result.Item1.ClientSitusAddress.EffectiveDate.ShouldBeEqualTo(input.ClientSitusAddress.EffectiveDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_enterprise_with_ClientSitusAddress_ReturnDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.TaxOffice);
            var result = Convert(input);
            Debug.Assert(input.ClientSitusAddress != null, "input.ClientSitusAddress != null");
            result.Item1.ClientSitusAddress.ReturnDate.ShouldBeEqualTo(input.ClientSitusAddress.ReturnDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_invalid_MvbaOwner_Address_AddressType__Should_return_an_error_Notification()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    AddressType = "foo"
                }
            };
            var result = Convert(input);
            result.Item2.IsValid.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_invalid_PropertyType__Should_return_an_error_Notification()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.TaxRollOwner = new Owner
            {
                Address = new Address
                {
                    AddressType = InformationSource.TaxOffice.Key
                }
            };
            input.PropertyType = "foo";
            var result = Convert(input);
            result.Item2.IsValid.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_invalid_ClientSitus_Address_AddressType__Should_return_success_Notification()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            var situsAddress = new Address();
            input.SetSitusAddress(situsAddress, "foo");
            var result = Convert(input);
            result.Item2.IsValid.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_invalid_TaxRollOwner_Address_AddressType__Should_return_an_error_Notification()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.TaxRollOwner = new Owner
            {
                Address = new Address
                {
                    AddressType = "foo"
                }
            };
            var result = Convert(input);
            result.Item2.IsValid.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_MvbaJudgmentDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local), InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaJudgmentDate is null));
            result.Item1.MvbaJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_MvbaJudgmentDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified), InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(result.Item1.MvbaJudgmentDate != null, "result.Item1.MvbaJudgmentDate != null");
            result.Item1.MvbaJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_MvbaJudgmentDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc), InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaJudgmentDate is null));
            result.Item1.MvbaJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_MvbaJudgmentDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local), InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaJudgmentDate is null));
            result.Item1.MvbaJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_MvbaJudgmentDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified), InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaJudgmentDate is null));
            result.Item1.MvbaJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_MvbaJudgmentDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc), InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaJudgmentDate is null));
            result.Item1.MvbaJudgmentDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_enterprise_with_MvbaJudgmentDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local), InformationSource.MVBA);
            var result = Convert(input);
            result.Item1.MvbaJudgmentDate.ShouldBeEqualTo(input.MvbaJudgmentDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_enterprise_with_MvbaJudgmentDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetJudgmentDate(new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local), InformationSource.MVBA);
            var result = Convert(input);
            result.Item1.MvbaJudgmentDate.ShouldNotBeNull();
            result.Item1.MvbaJudgmentDate.ShouldBeEqualTo(input.MvbaJudgmentDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_MvbaOwner_Address_EffectiveDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local),
                    AddressType = InformationSource.MVBA.DatabaseKey
                }
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaOwner is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address.EffectiveDate is null));
            result.Item1.MvbaOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_MvbaOwner_Address_EffectiveDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified),
                    AddressType = InformationSource.MVBA.DatabaseKey
                }
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaOwner is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address.EffectiveDate is null));
            result.Item1.MvbaOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_MvbaOwner_Address_EffectiveDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc),
                    AddressType = InformationSource.MVBA.DatabaseKey
                }
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaOwner is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address.EffectiveDate is null));
            result.Item1.MvbaOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_MvbaOwner_Address_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local),
                    AddressType = InformationSource.MVBA.DatabaseKey
                }
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaOwner is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address.ReturnDate is null));
            result.Item1.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_MvbaOwner_Address_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified),
                    AddressType = InformationSource.MVBA.DatabaseKey
                }
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaOwner is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address.ReturnDate is null));
            result.Item1.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_MvbaOwner_Address_ReturnDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc),
                    AddressType = InformationSource.MVBA.DatabaseKey
                }
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaOwner is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address.ReturnDate is null));
            result.Item1.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_MvbaOwner_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    AddressType = InformationSource.MVBA.DatabaseKey,
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                }
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaOwner is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address.ReturnDate is null));
            result.Item1.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_MvbaOwner_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    AddressType = InformationSource.MVBA.DatabaseKey,
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                }
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaOwner is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address.ReturnDate is null));
            result.Item1.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_MvbaOwner_ReturnDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    AddressType = InformationSource.MVBA.DatabaseKey,
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                }
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaOwner is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address is null));
            Debug.Assert(!(result.Item1.MvbaOwner.Address.ReturnDate is null));
            result.Item1.MvbaOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_MvbaSitusAddress_EffectiveDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.EffectiveDate is null));
            result.Item1.MvbaSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_MvbaSitusAddress_EffectiveDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.EffectiveDate is null));
            result.Item1.MvbaSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_MvbaSitusAddress_EffectiveDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.EffectiveDate is null));
            result.Item1.MvbaSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_MvbaSitusAddress_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.ReturnDate is null));
            result.Item1.MvbaSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_MvbaSitusAddress_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.ReturnDate is null));
            result.Item1.MvbaSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_impact_with_MvbaSitusAddress_ReturnDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.ReturnDate is null));
            result.Item1.MvbaSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_MvbaSitusAddress_EffectiveDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.EffectiveDate is null));
            result.Item1.MvbaSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_MvbaSitusAddress_EffectiveDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.EffectiveDate is null));
            result.Item1.MvbaSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_MvbaSitusAddress_EffectiveDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.EffectiveDate is null));
            result.Item1.MvbaSitusAddress.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_MvbaSitusAddress_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.ReturnDate is null));
            result.Item1.MvbaSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_MvbaSitusAddress_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.ReturnDate is null));
            result.Item1.MvbaSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_impact_with_MvbaSitusAddress_ReturnDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc)
                },
                InformationSource.MVBA);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress.ReturnDate is null));
            result.Item1.MvbaSitusAddress.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_enterprise_with_MvbaSitusAddress_EffectiveDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.MVBA);
            Debug.Assert(!(input.MvbaSitusAddress is null));
            var result = Convert(input);
            Debug.Assert(!(result.Item1.MvbaSitusAddress is null));
            result.Item1.MvbaSitusAddress.EffectiveDate.ShouldBeEqualTo(input.MvbaSitusAddress.EffectiveDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_from_enterprise_with_MvbaSitusAddress_ReturnDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.PrimaryDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.MVBA);
            Debug.Assert(!(input.MvbaSitusAddress is null));
            var result = Convert(input);
            result.Item1.MvbaSitusAddress.ShouldNotBeNull();
            result.Item1.MvbaSitusAddress.ReturnDate.ShouldBeEqualTo(input.MvbaSitusAddress.ReturnDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_enterprise_with_MvbaSitusAddress_EffectiveDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.MVBA);
            Debug.Assert(!(input.MvbaSitusAddress is null));
            var result = Convert(input);
            result.Item1.MvbaSitusAddress.ShouldNotBeNull();
            result.Item1.MvbaSitusAddress.EffectiveDate.ShouldBeEqualTo(input.MvbaSitusAddress.EffectiveDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_OneOff_PropertyAccount_from_enterprise_with_MvbaSitusAddress_ReturnDate__Should_copy_it()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.OneOffDataLoad = new DataLoad();
            input.SetSitusAddress(new Address
                {
                    Street = "123 Main St.",
                    ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local)
                },
                InformationSource.MVBA);
            Debug.Assert(!(input.MvbaSitusAddress is null));
            var result = Convert(input);
            result.Item1.MvbaSitusAddress.ShouldNotBeNull();
            result.Item1.MvbaSitusAddress.ReturnDate.ShouldBeEqualTo(input.MvbaSitusAddress.ReturnDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC());
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_null_MvbaOwner_Address_AddressType__Should_return_an_error_Notification()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.MvbaOwner = new Owner
            {
                Address = new Address
                {
                    AddressType = null
                }
            };
            var result = Convert(input);
            result.Item2.IsValid.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_null_PropertyType__Should_return_an_error_Notification()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.TaxRollOwner = new Owner
            {
                Address = new Address
                {
                    AddressType = InformationSource.TaxOffice.Key
                }
            };
            input.PropertyType = null;
            var result = Convert(input);
            result.Item2.IsValid.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_null_Situs_Address_AddressType__Should_be_converted()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.SetSitusAddress(new Address
                {
                    AddressType = null
                },
                InformationSource.MVBA);
            var result = Convert(input);
            result.Item2.IsValid.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_null_TaxRollOwner_Address_AddressType__Should_return_an_error_Notification()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.TaxRollOwner = new Owner
            {
                Address = new Address
                {
                    AddressType = null
                }
            };
            var result = Convert(input);
            result.Item2.IsValid.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_only_tax_records_in_a_client_Subjurisdiction_with_IsSelectForProcessing_set_to_False__result_should_only_have_NonClientTaxRecords()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithoutSelectForProcessing);
            var result = Convert(input);
            result.Item1.TaxRecords.ShouldBeEmpty();
            result.Item1.NonClientTaxRecords.ShouldNotBeNull();
            Debug.Assert(!(result.Item1.NonClientTaxRecords is null));
            result.Item1.NonClientTaxRecords.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_only_tax_records_in_a_client_Subjurisdiction_with_IsSelectForProcessing_set_to_True__result_should_only_have_TaxRecords()
        {
            var input = CreatePropertyAccount(_clientSubjurisdictionWithSelectForProcessing);
            var result = Convert(input);
            result.Item1.NonClientTaxRecords.ShouldBeNull();
            result.Item1.TaxRecords.ShouldNotBeNull();
            result.Item1.TaxRecords.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_only_tax_records_in_a_non_client_Subjurisdiction_with_IsClientForProcessing_set_to_False__result_should_only_have_NonClientTaxRecords()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            var result = Convert(input);
            result.Item1.TaxRecords.ShouldBeEmpty();
            result.Item1.NonClientTaxRecords.ShouldNotBeNull();
            Debug.Assert(!(result.Item1.NonClientTaxRecords is null));
            result.Item1.NonClientTaxRecords.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_only_tax_records_in_a_non_client_Subjurisdiction_with_IsClientForProcessing_set_to_True__result_should_only_have_NonClientTaxRecords()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithSelectForProcessing);
            var result = Convert(input);
            result.Item1.TaxRecords.ShouldBeEmpty();
            result.Item1.NonClientTaxRecords.ShouldNotBeNull();
            Debug.Assert(!(result.Item1.NonClientTaxRecords is null));
            result.Item1.NonClientTaxRecords.Count.ShouldBeEqualTo(1);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_Primary_DataLoadDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            if (input.PrimaryDataLoad is null)
            {
                input.PrimaryDataLoad = new DataLoad();
            }

            input.PrimaryDataLoad.FileDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.LastUpdatedByClient is null));
            result.Item1.LastUpdatedByClient.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_Primary_DataLoadDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            if (input.PrimaryDataLoad is null)
            {
                input.PrimaryDataLoad = new DataLoad();
            }

            input.PrimaryDataLoad.FileDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.LastUpdatedByClient is null));
            result.Item1.LastUpdatedByClient.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_Primary_DataLoadDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            if (input.PrimaryDataLoad is null)
            {
                input.PrimaryDataLoad = new DataLoad();
            }

            input.PrimaryDataLoad.FileDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.LastUpdatedByClient is null));
            result.Item1.LastUpdatedByClient.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_TaxRollOwner_Address_EffectiveDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.TaxRollOwner.Address = new Address
            {
                EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local),
                AddressType = InformationSource.TaxOffice.DatabaseKey
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.TaxRollOwner.Address is null));
            Debug.Assert(!(result.Item1.TaxRollOwner.Address.EffectiveDate is null));
            result.Item1.TaxRollOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_TaxRollOwner_Address_EffectiveDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.TaxRollOwner.Address = new Address
            {
                EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified),
                AddressType = InformationSource.TaxOffice.DatabaseKey
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.TaxRollOwner.Address is null));
            Debug.Assert(!(result.Item1.TaxRollOwner.Address.EffectiveDate is null));
            result.Item1.TaxRollOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_TaxRollOwner_Address_EffectiveDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.TaxRollOwner.Address = new Address
            {
                EffectiveDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc),
                AddressType = InformationSource.TaxOffice.DatabaseKey
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.TaxRollOwner.Address is null));
            Debug.Assert(!(result.Item1.TaxRollOwner.Address.EffectiveDate is null));
            result.Item1.TaxRollOwner.Address.EffectiveDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_TaxRollOwner_Address_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.TaxRollOwner.Address = new Address
            {
                ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local),
                AddressType = InformationSource.TaxOffice.DatabaseKey
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.TaxRollOwner.Address is null));
            Debug.Assert(!(result.Item1.TaxRollOwner.Address.ReturnDate is null));
            result.Item1.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_TaxRollOwner_Address_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.TaxRollOwner.Address = new Address
            {
                ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified),
                AddressType = InformationSource.TaxOffice.DatabaseKey
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.TaxRollOwner.Address is null));
            Debug.Assert(!(result.Item1.TaxRollOwner.Address.ReturnDate is null));
            result.Item1.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_TaxRollOwner_Address_ReturnDate_Kind_set_to__Utc__Should_keep_that_field_Kind_as_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            input.TaxRollOwner.Address = new Address
            {
                ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc),
                AddressType = InformationSource.TaxOffice.DatabaseKey
            };
            var result = Convert(input);
            Debug.Assert(!(result.Item1.TaxRollOwner.Address is null));
            Debug.Assert(!(result.Item1.TaxRollOwner.Address.ReturnDate is null));
            result.Item1.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_TaxRollOwner_ReturnDate_Kind_set_to__Local__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            Debug.Assert(!(input.TaxRollOwner.Address is null));
            input.TaxRollOwner.Address.ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Local);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.TaxRollOwner.Address is null));
            Debug.Assert(!(result.Item1.TaxRollOwner.Address.ReturnDate is null));
            result.Item1.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_TaxRollOwner_ReturnDate_Kind_set_to__Unspecified__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            Debug.Assert(!(input.TaxRollOwner.Address is null));
            input.TaxRollOwner.Address.ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Unspecified);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.TaxRollOwner.Address is null));
            Debug.Assert(!(result.Item1.TaxRollOwner.Address.ReturnDate is null));
            result.Item1.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }

        [Test][Retry(2)]
        public void Given_a_PropertyAccount_with_TaxRollOwner_ReturnDate_Kind_set_to__Utc__Should_convert_that_field_to_UTC()
        {
            var input = CreatePropertyAccount(_nonClientSubjurisdictionWithoutSelectForProcessing);
            Debug.Assert(!(input.TaxRollOwner.Address is null));
            input.TaxRollOwner.Address.ReturnDate = new DateTime(2016, 2, 26, 12, 30, 1, DateTimeKind.Utc);
            var result = Convert(input);
            Debug.Assert(!(result.Item1.TaxRollOwner.Address is null));
            Debug.Assert(!(result.Item1.TaxRollOwner.Address.ReturnDate is null));
            result.Item1.TaxRollOwner.Address.ReturnDate.Value.Kind.ShouldBeEqualTo(DateTimeKind.Utc);
        }
    }
}
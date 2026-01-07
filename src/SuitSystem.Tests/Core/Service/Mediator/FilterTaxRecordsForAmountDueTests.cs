using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Tests.Core.Service.Mediator
{
    
    [UsedImplicitly]
    public class FilterTaxRecordsForAmountDueTests
    {
        [TestFixture]
        public class When_asked_to_FilterTaxRecords : IntegrationTestBase
        {
            [Test][Retry(2)]
            public void Given_HalfPays_is_Include_and_HalfPayType_is_Accounts_and_there_are_HalfPay_tax_records_and_no_other_filters_match__Should_return_all_the_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Half.Key
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    HalfPayType = AccountsOrTaxRecords.Accounts,
                    HalfPays = Option_IncludeExcludeOnly.Include
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(taxRecordsBefore.Count);
            }

            [Test][Retry(2)]
            public void Given_HalfPays_is_Include_and_HalfPayType_is_TaxRecords_and_there_are_HalfPay_tax_records_and_no_other_filters_match__Should_return_all_the_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Half.Key
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    HalfPayType = AccountsOrTaxRecords.TaxRecords,
                    HalfPays = Option_IncludeExcludeOnly.Include
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(taxRecordsBefore.Count);
            }
            [Test][Retry(2)]
            public void Given_HalfPays_is_Exclude_and_HalfPayType_is_Accounts_and_there_are_HalfPay_tax_records_and_no_other_filters_match__Should_return_no_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Half.Key
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    HalfPayType = AccountsOrTaxRecords.Accounts,
                    HalfPays = Option_IncludeExcludeOnly.Exclude
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(0);
            }

            [Test][Retry(2)]
            public void Given_HalfPays_is_Exclude_and_HalfPayType_is_TaxRecords_and_there_are_HalfPay_tax_records_and_no_other_filters_match__Should_only_return_non_HalfPay_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Half.Key,
                        TaxYear = mediator.CurrentDate().Year
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Half.Key,
                        TaxYear = mediator.CurrentDate().Year - 2
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    HalfPayType = AccountsOrTaxRecords.TaxRecords,
                    HalfPays = Option_IncludeExcludeOnly.Exclude
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(taxRecordsBefore.Count(x => x.PaidIndicator != PaidIndicatorType.Half.Key));
            }
            [Test][Retry(2)]
            public void Given_HalfPays_is_Only_and_HalfPayType_is_Accounts_and_there_are_HalfPay_tax_records_and_no_other_filters_match__Should_return_all_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Half.Key
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    HalfPayType = AccountsOrTaxRecords.Accounts,
                    HalfPays = Option_IncludeExcludeOnly.Only
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(taxRecordsBefore.Count);
            }
            [Test][Retry(2)]
            public void Given_HalfPays_is_Only_and_HalfPayType_is_Accounts_and_there_are_no_HalfPay_tax_records_and_no_other_filters_match__Should_return_no_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    HalfPayType = AccountsOrTaxRecords.Accounts,
                    HalfPays = Option_IncludeExcludeOnly.Only
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(0);
            }

            [Test][Retry(2)]
            public void Given_HalfPays_is_Only_and_HalfPayType_is_TaxRecords_and_there_are_HalfPay_tax_records_and_no_other_filters_match__Should_only_return_HalfPay_tax_records()
            {
                // todo or should it return them all
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Half.Key,
                        TaxYear = mediator.CurrentDate().Year
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Half.Key,
                        TaxYear = mediator.CurrentDate().Year - 2
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    HalfPayType = AccountsOrTaxRecords.TaxRecords,
                    HalfPays = Option_IncludeExcludeOnly.Only
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(taxRecordsBefore.Count(x=>x.IsHalfPay()));
            }

            [Test][Retry(2)]
            public void Given_QuarterPays_is_Include_and_QuarterPayType_is_Accounts_and_there_are_QuarterPay_tax_records_and_no_other_filters_match__Should_return_all_the_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Quarter.Key
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    QuarterPayType = AccountsOrTaxRecords.Accounts,
                    QuarterPays = Option_IncludeExcludeOnly.Include
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(taxRecordsBefore.Count);
            }

            [Test][Retry(2)]
            public void Given_QuarterPays_is_Include_and_QuarterPayType_is_TaxRecords_and_there_are_QuarterPay_tax_records_and_no_other_filters_match__Should_return_all_the_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Quarter.Key
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    QuarterPayType = AccountsOrTaxRecords.TaxRecords,
                    QuarterPays = Option_IncludeExcludeOnly.Include
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(taxRecordsBefore.Count);
            }
            [Test][Retry(2)]
            public void Given_QuarterPays_is_Exclude_and_QuarterPayType_is_Accounts_and_there_are_QuarterPay_tax_records_and_no_other_filters_match__Should_return_no_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Quarter.Key
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    QuarterPayType = AccountsOrTaxRecords.Accounts,
                    QuarterPays = Option_IncludeExcludeOnly.Exclude
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(0);
            }

            [Test][Retry(2)]
            public void Given_QuarterPays_is_Exclude_and_QuarterPayType_is_TaxRecords_and_there_are_QuarterPay_tax_records_and_no_other_filters_match__Should_only_return_non_QuarterPay_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Quarter.Key,
                        TaxYear = mediator.CurrentDate().Year
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Quarter.Key,
                        TaxYear = mediator.CurrentDate().Year - 2
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    QuarterPayType = AccountsOrTaxRecords.TaxRecords,
                    QuarterPays = Option_IncludeExcludeOnly.Exclude
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(taxRecordsBefore.Count(x => x.PaidIndicator != PaidIndicatorType.Quarter.Key));
            }
            [Test][Retry(2)]
            public void Given_QuarterPays_is_Only_and_QuarterPayType_is_Accounts_and_there_are_QuarterPay_tax_records_and_no_other_filters_match__Should_return_all_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Quarter.Key
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    QuarterPayType = AccountsOrTaxRecords.Accounts,
                    QuarterPays = Option_IncludeExcludeOnly.Only
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(taxRecordsBefore.Count);
            }
            [Test][Retry(2)]
            public void Given_QuarterPays_is_Only_and_QuarterPayType_is_Accounts_and_there_are_no_QuarterPay_tax_records_and_no_other_filters_match__Should_return_no_tax_records()
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    QuarterPayType = AccountsOrTaxRecords.Accounts,
                    QuarterPays = Option_IncludeExcludeOnly.Only
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(0);
            }

            [Test][Retry(2)]
            public void Given_QuarterPays_is_Only_and_QuarterPayType_is_TaxRecords_and_there_are_QuarterPay_tax_records_and_no_other_filters_match__Should_only_return_QuarterPay_tax_records()
            {
                // todo or should it return them all
                var mediator = IoCUtility.GetInstance<IMediator>();
                var taxRecordsBefore = new List<TaxRecord>
                {
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Quarter.Key,
                        TaxYear = mediator.CurrentDate().Year
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.Quarter.Key,
                        TaxYear = mediator.CurrentDate().Year - 2
                    },
                    new TaxRecord
                    {
                        PaidIndicator = PaidIndicatorType.No.Key
                    }
                };
                var queryModel = new SubstantialListQueryModel
                {
                    QuarterPayType = AccountsOrTaxRecords.TaxRecords,
                    QuarterPays = Option_IncludeExcludeOnly.Only
                };

                var taxRecordsAfter = mediator.Send(new SuitSystem.Core.Service.Mediator.FilterTaxRecords.Request(taxRecordsBefore, queryModel)).Result;
                taxRecordsAfter.Count.ShouldBeEqualTo(taxRecordsBefore.Count(x => x.IsQuarterPay()));
            }
        }
    }
}

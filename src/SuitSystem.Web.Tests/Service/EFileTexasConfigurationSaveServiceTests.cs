using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Service
{
    [UsedImplicitly]
    public class EFileTexasConfigurationSaveServiceTests
    {
        [TestFixture]
        public class When_asked_to_get_efileconfiguration_case_type_codes : SubcutaneousIntegrationTestBase
        {
            private GetEFileTexasCaseTypeConfigurations _eFileTexasConfigurationSaveService;
            private List<EFileTexasConfiguration> _eFileTexasConfigurations;
            private EFilingConfigurationModel _eFilingConfigurationModel;

            protected override void Before_Each_Test()
            {
	            base.Before_Each_Test();
                _eFileTexasConfigurationSaveService = IoCUtility.GetInstance<GetEFileTexasCaseTypeConfigurations>();

                _eFilingConfigurationModel = new EFilingConfigurationModel
                {
                    FilingType = EFileTexasFilingType.Initial.Key,
                    CaseTypes = new EFileTexasModels
                    {
                        SuitCode = new EFileTexasModel
                        {
                            Code = new CodeModel
                            {
                                Key = "suitCode",
                                Value = "suitValue"
                            }
                        },
                        TaxWarrantCode = new EFileTexasModel
                        {
                            Code = new CodeModel
                            {
                                Key = "taxWarrantCode",
                                Value = "taxWarrantValue"
                            }
                        }
                    }
                };
            }

            [Test][Retry(2)]
            public void Should_return_fully_populated_case_type_eFileConfigurations()
            {
                Test.Given(_eFileTexasConfigurationSaveService)
                    .When(Asked_to_get_case_type_eFileConfigurations)
                    .Should(Return_case_type_eFileConfigurations_with_user_populated_values)
                    .Verify();
            }

            private void Asked_to_get_case_type_eFileConfigurations()
            {
                _eFileTexasConfigurations = _eFileTexasConfigurationSaveService.Get(_eFilingConfigurationModel);
            }

            private void Return_case_type_eFileConfigurations_with_user_populated_values()
            {
                _eFileTexasConfigurations[0].Code.ShouldBeEqualTo(_eFilingConfigurationModel.CaseTypes.SuitCode.Code.Key);
                _eFileTexasConfigurations[0].Name.ShouldBeEqualTo(_eFilingConfigurationModel.CaseTypes.SuitCode.Code.Value);
                _eFileTexasConfigurations[0].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasConfigurations[0].ConfigurationType.ShouldBeEqualTo(EFileTexasConfigurationType.SuitCaseType);

                _eFileTexasConfigurations[1].Code.ShouldBeEqualTo(_eFilingConfigurationModel.CaseTypes.TaxWarrantCode.Code.Key);
                _eFileTexasConfigurations[1].Name.ShouldBeEqualTo(_eFilingConfigurationModel.CaseTypes.TaxWarrantCode.Code.Value);
                _eFileTexasConfigurations[1].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasConfigurations[1].ConfigurationType.ShouldBeEqualTo(EFileTexasConfigurationType.TaxWarrantCaseType);
            }
        }

        [TestFixture]
        public class When_asked_to_get_efileconfiguration_codes : SubcutaneousIntegrationTestBase
        {
            private GetEFileTexasConfigurations _eFileTexasConfigurationSaveService;
            private List<EFileTexasConfiguration> _eFileTexasConfigurations;
            private EFilingConfigurationModel _eFilingConfigurationModel;

            protected override void Before_Each_Test()
            {
	            base.Before_Each_Test();

                _eFileTexasConfigurationSaveService = IoCUtility.GetInstance<GetEFileTexasConfigurations>();

                _eFilingConfigurationModel = new EFilingConfigurationModel
                {
                    FilingType = EFileTexasFilingType.Initial.Key,
                    CourtCode = new EFileTexasModel
                    {
                        Code = new CodeModel
                        {
                            Key = "courtCode",
                            Value = "courtValue"
                        }
                    },
                    FilerType = new EFileTexasModel
                    {
                        Code = new CodeModel
                        {
                            Key = "filerTypeCode",
                            Value = "filerTypeValue"
                        }
                    },
                    CaseCategory = new EFileTexasModel
                    {
                        Code = new CodeModel
                        {
                            Key = "caseCategoryCode",
                            Value = "caseCategoryValue"
                        }
                    },
                    RemedyType = new EFileTexasModel
                    {
                        Code = new CodeModel
                        {
                            Key = "remedyTypeCode",
                            Value = "remedyTypeValue"
                        }
                    },
                    CaseTypes = new EFileTexasModels
                    {
                        SuitCode = new EFileTexasModel
                        {
                            Code = new CodeModel
                            {
                                Key = "suitCode",
                                Value = "suitValue"
                            }
                        },
                        TaxWarrantCode = new EFileTexasModel
                        {
                            Code = new CodeModel
                            {
                                Key = "taxWarrantCode",
                                Value = "taxWarrantValue"
                            }
                        }
                    }
                };
            }

            [Test][Retry(2)]
            public void Should_return_fully_populated_eFileConfigurations()
            {
                Test.Given(_eFileTexasConfigurationSaveService)
                    .When(Asked_to_get_eFileConfigurations)
                    .Should(Return_eFileConfigurations_with_user_populated_values)
                    .Verify();
            }

            private void Asked_to_get_eFileConfigurations()
            {
                _eFileTexasConfigurations = _eFileTexasConfigurationSaveService.Get(_eFilingConfigurationModel);
            }

            private void Return_eFileConfigurations_with_user_populated_values()
            {
                _eFileTexasConfigurations[0].Code.ShouldBeEqualTo(_eFilingConfigurationModel.CourtCode.Code.Key);
                _eFileTexasConfigurations[0].Name.ShouldBeEqualTo(_eFilingConfigurationModel.CourtCode.Code.Value);
                _eFileTexasConfigurations[0].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasConfigurations[0].ConfigurationType.ShouldBeEqualTo(EFileTexasConfigurationType.Court);

                _eFileTexasConfigurations[1].Code.ShouldBeEqualTo(_eFilingConfigurationModel.FilerType.Code.Key);
                _eFileTexasConfigurations[1].Name.ShouldBeEqualTo(_eFilingConfigurationModel.FilerType.Code.Value);
                _eFileTexasConfigurations[1].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasConfigurations[1].ConfigurationType.ShouldBeEqualTo(EFileTexasConfigurationType.FilerType);

                _eFileTexasConfigurations[2].Code.ShouldBeEqualTo(_eFilingConfigurationModel.CaseCategory.Code.Key);
                _eFileTexasConfigurations[2].Name.ShouldBeEqualTo(_eFilingConfigurationModel.CaseCategory.Code.Value);
                _eFileTexasConfigurations[2].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasConfigurations[2].ConfigurationType.ShouldBeEqualTo(EFileTexasConfigurationType.CaseCategory);

                _eFileTexasConfigurations[3].Code.ShouldBeEqualTo(_eFilingConfigurationModel.RemedyType.Code.Key);
                _eFileTexasConfigurations[3].Name.ShouldBeEqualTo(_eFilingConfigurationModel.RemedyType.Code.Value);
                _eFileTexasConfigurations[3].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasConfigurations[3].ConfigurationType.ShouldBeEqualTo(EFileTexasConfigurationType.RemedyType);

                _eFileTexasConfigurations[4].Code.ShouldBeEqualTo(_eFilingConfigurationModel.CaseTypes.SuitCode.Code.Key);
                _eFileTexasConfigurations[4].Name.ShouldBeEqualTo(_eFilingConfigurationModel.CaseTypes.SuitCode.Code.Value);
                _eFileTexasConfigurations[4].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasConfigurations[4].ConfigurationType.ShouldBeEqualTo(EFileTexasConfigurationType.SuitCaseType);

                _eFileTexasConfigurations[5].Code.ShouldBeEqualTo(_eFilingConfigurationModel.CaseTypes.TaxWarrantCode.Code.Key);
                _eFileTexasConfigurations[5].Name.ShouldBeEqualTo(_eFilingConfigurationModel.CaseTypes.TaxWarrantCode.Code.Value);
                _eFileTexasConfigurations[5].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasConfigurations[5].ConfigurationType.ShouldBeEqualTo(EFileTexasConfigurationType.TaxWarrantCaseType);
            }
        }

        [TestFixture]
        public class When_asked_to_get_efileconfiguration_damage_amount_type_codes : SubcutaneousIntegrationTestBase
        {
            private CodeModel _damageAmountType1;
            private CodeModel _damageAmountType2;
            private GetEFileTexasDamageAmountTypeConfigurations _eFileTexasConfigurationSaveService;
            private List<EFileTexasDamageAmountTypeConfiguration> _eFileTexasDamageAmountTypeConfigurations;
            private EFilingConfigurationModel _eFilingConfigurationModel;

            protected override void Before_Each_Test()
            {
	            base.Before_Each_Test();

                _eFileTexasConfigurationSaveService = IoCUtility.GetInstance<GetEFileTexasDamageAmountTypeConfigurations>();

                _damageAmountType1 = new CodeModel
                {
                    Key = "code1",
                    Value = "value1"
                };

                _damageAmountType2 = new CodeModel
                {
                    Key = "code2",
                    Value = "value2"
                };
                _eFilingConfigurationModel = new EFilingConfigurationModel
                {
                    FilingType = EFileTexasFilingType.Initial.Key,
                    DamageAmountType = new EFileTexasModelWithType
                    {
                        Codes = new List<CodeWithTypeModel>
                        {
                            new CodeWithTypeModel
                            {
                                Code = _damageAmountType1,
                                Type = DamageAmountType.Low.Key
                            },
                            new CodeWithTypeModel
                            {
                                Code = _damageAmountType2,
                                Type = DamageAmountType.Medium.Key
                            }
                        }
                    }
                };
            }

            [Test][Retry(2)]
            public void Should_return_fully_populated_damage_amount_type_eFileConfigurations()
            {
                Test.Given(_eFileTexasConfigurationSaveService)
                    .When(Asked_to_get_damage_amount_type_eFileConfigurations)
                    .Should(Return_damage_amount_type_eFileConfigurations_with_user_populated_values)
                    .Verify();
            }

            private void Asked_to_get_damage_amount_type_eFileConfigurations()
            {
                _eFileTexasDamageAmountTypeConfigurations = GetEFileTexasDamageAmountTypeConfigurations.Get(_eFilingConfigurationModel);
            }

            private void Return_damage_amount_type_eFileConfigurations_with_user_populated_values()
            {
                _eFileTexasDamageAmountTypeConfigurations[0].Code.ShouldBeEqualTo(_damageAmountType1.Key);
                _eFileTexasDamageAmountTypeConfigurations[0].Name.ShouldBeEqualTo(_damageAmountType1.Value);
                _eFileTexasDamageAmountTypeConfigurations[0].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasDamageAmountTypeConfigurations[0].DamageAmountType.ShouldBeEqualTo(DamageAmountType.Low);

                _eFileTexasDamageAmountTypeConfigurations[1].Code.ShouldBeEqualTo(_damageAmountType2.Key);
                _eFileTexasDamageAmountTypeConfigurations[1].Name.ShouldBeEqualTo(_damageAmountType2.Value);
                _eFileTexasDamageAmountTypeConfigurations[1].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasDamageAmountTypeConfigurations[1].DamageAmountType.ShouldBeEqualTo(DamageAmountType.Medium);
            }
        }


        [TestFixture]
        public class When_asked_to_get_party_code : SubcutaneousIntegrationTestBase
        {
            private GetEFileTexasPartyTypeConfiguration _eFileTexasConfigurationSaveService;
            private EFileTexasConfigurationType _eFileTexasConfigurationType;
            private EFileTexasPartyTypeConfiguration _eFileTexasPartyTypeConfiguration;
            private SelectedEFilingCodes _selectedEFilingCodes;

            protected override void Before_Each_Test()
            {
	            base.Before_Each_Test();

                _eFileTexasConfigurationSaveService = IoCUtility.GetInstance<GetEFileTexasPartyTypeConfiguration>();

                _selectedEFilingCodes = new SelectedEFilingCodes
                {
                    FilingType = EFileTexasFilingType.Initial.Key,
                    PartyConfiguration = new CodeWithTypeModel
                    {
                        Code = new CodeModel
                        {
                            Key = "code",
                            Value = "value"
                        },
                        Type = SuitCaseEntityType.CoPlaintiff.Key
                    }
                };
                _eFileTexasConfigurationType = EFileTexasConfigurationType.SuitCaseType;
            }

            [Test][Retry(2)]
            public void Should_return_fully_populated_party_code()
            {
                Test.Given(_eFileTexasConfigurationSaveService)
                    .When(Asked_to_get_party_code)
                    .Should(Return_party_code_with_user_populated_values)
                    .Verify();
            }

            private void Asked_to_get_party_code()
            {
                _eFileTexasPartyTypeConfiguration = _eFileTexasConfigurationSaveService.Get(_selectedEFilingCodes, _eFileTexasConfigurationType);
            }

            private void Return_party_code_with_user_populated_values()
            {
                _eFileTexasPartyTypeConfiguration.Code.ShouldBeEqualTo(_selectedEFilingCodes.PartyConfiguration.Code.Key);
                _eFileTexasPartyTypeConfiguration.Name.ShouldBeEqualTo(_selectedEFilingCodes.PartyConfiguration.Code.Value);
                _eFileTexasPartyTypeConfiguration.FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_selectedEFilingCodes.FilingType));
                _eFileTexasPartyTypeConfiguration.CaseType.ShouldBeEqualTo(_eFileTexasConfigurationType);
                _eFileTexasPartyTypeConfiguration.PartyType.ShouldBeEqualTo(SuitCaseEntityType.CoPlaintiff);
            }
        }


        [TestFixture]
        public class When_asked_to_get_suit_party_codes : SubcutaneousIntegrationTestBase
        {
            private GetEFileTexasSuitPartyTypeConfigurations _eFileTexasConfigurationSaveService;
            private EFileTexasConfigurationType _eFileTexasConfigurationType;
            private List<EFileTexasPartyTypeConfiguration> _eFileTexasPartyTypeConfigurations;
            private EFilingConfigurationModel _eFilingConfigurationModel;

            protected override void Before_Each_Test()
            {
	            base.Before_Each_Test();

                _eFileTexasConfigurationSaveService = IoCUtility.GetInstance<GetEFileTexasSuitPartyTypeConfigurations>();

                _eFilingConfigurationModel = new EFilingConfigurationModel
                {
                    FilingType = EFileTexasFilingType.Initial.Key,
                    SuitPartyType = new EFileTexasModelWithType
                    {
                        Codes = new List<CodeWithTypeModel>
                        {
                            new CodeWithTypeModel
                            {
                                Code = new CodeModel
                                {
                                    Key = "code1",
                                    Value = "value1"
                                },
                                Type = SuitCaseEntityType.CoPlaintiff.Key
                            },
                            new CodeWithTypeModel
                            {
                                Code = new CodeModel
                                {
                                    Key = "code2",
                                    Value = "value2"
                                },
                                Type = SuitCaseEntityType.Lienholder.Key
                            }
                        }
                    }
                };
                _eFileTexasConfigurationType = EFileTexasConfigurationType.SuitCaseType;
            }

            [Test][Retry(2)]
            public void Should_return_fully_populated_party_code()
            {
                Test.Given(_eFileTexasConfigurationSaveService)
                    .When(Asked_to_get_party_codes)
                    .Should(Return_party_codes_with_user_populated_values)
                    .Verify();
            }

            private void Asked_to_get_party_codes()
            {
                _eFileTexasPartyTypeConfigurations = _eFileTexasConfigurationSaveService.Get(_eFilingConfigurationModel);
            }

            private void Return_party_codes_with_user_populated_values()
            {
                _eFileTexasPartyTypeConfigurations[0].Code.ShouldBeEqualTo(_eFilingConfigurationModel.SuitPartyType.Codes[0].Code.Key);
                _eFileTexasPartyTypeConfigurations[0].Name.ShouldBeEqualTo(_eFilingConfigurationModel.SuitPartyType.Codes[0].Code.Value);
                _eFileTexasPartyTypeConfigurations[0].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasPartyTypeConfigurations[0].CaseType.ShouldBeEqualTo(_eFileTexasConfigurationType);
                _eFileTexasPartyTypeConfigurations[0].PartyType.ShouldBeEqualTo(SuitCaseEntityType.CoPlaintiff);

                _eFileTexasPartyTypeConfigurations[1].Code.ShouldBeEqualTo(_eFilingConfigurationModel.SuitPartyType.Codes[1].Code.Key);
                _eFileTexasPartyTypeConfigurations[1].Name.ShouldBeEqualTo(_eFilingConfigurationModel.SuitPartyType.Codes[1].Code.Value);
                _eFileTexasPartyTypeConfigurations[1].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasPartyTypeConfigurations[1].CaseType.ShouldBeEqualTo(_eFileTexasConfigurationType);
                _eFileTexasPartyTypeConfigurations[1].PartyType.ShouldBeEqualTo(SuitCaseEntityType.Lienholder);
            }
        }


        [TestFixture]
        public class When_asked_to_get_tax_warrant_party_codes : SubcutaneousIntegrationTestBase
        {
            private GetEFileTexasTaxWarrantPartyTypeConfigurations _eFileTexasConfigurationSaveService;
            private EFileTexasConfigurationType _eFileTexasConfigurationType;
            private List<EFileTexasPartyTypeConfiguration> _eFileTexasPartyTypeConfigurations;
            private EFilingConfigurationModel _eFilingConfigurationModel;

            protected override void Before_Each_Test()
            {
	            base.Before_Each_Test();

                _eFileTexasConfigurationSaveService = IoCUtility.GetInstance<GetEFileTexasTaxWarrantPartyTypeConfigurations>();

                _eFilingConfigurationModel = new EFilingConfigurationModel
                {
                    FilingType = EFileTexasFilingType.Initial.Key,
                    TaxWarrantPartyType = new EFileTexasModelWithType
                    {
                        Codes = new List<CodeWithTypeModel>
                        {
                            new CodeWithTypeModel
                            {
                                Code = new CodeModel
                                {
                                    Key = "code1",
                                    Value = "value1"
                                },
                                Type = SuitCaseEntityType.CoPlaintiff.Key
                            },
                            new CodeWithTypeModel
                            {
                                Code = new CodeModel
                                {
                                    Key = "code2",
                                    Value = "value2"
                                },
                                Type = SuitCaseEntityType.Lienholder.Key
                            }
                        }
                    }
                };
                _eFileTexasConfigurationType = EFileTexasConfigurationType.TaxWarrantCaseType;
            }

            [Test][Retry(2)]
            public void Should_return_fully_populated_party_code()
            {
                Test.Given(_eFileTexasConfigurationSaveService)
                    .When(Asked_to_get_party_codes)
                    .Should(Return_party_codes_with_user_populated_values)
                    .Verify();
            }

            private void Asked_to_get_party_codes()
            {
                _eFileTexasPartyTypeConfigurations = _eFileTexasConfigurationSaveService.Get(_eFilingConfigurationModel);
            }

            private void Return_party_codes_with_user_populated_values()
            {
                _eFileTexasPartyTypeConfigurations[0].Code.ShouldBeEqualTo(_eFilingConfigurationModel.TaxWarrantPartyType.Codes[0].Code.Key);
                _eFileTexasPartyTypeConfigurations[0].Name.ShouldBeEqualTo(_eFilingConfigurationModel.TaxWarrantPartyType.Codes[0].Code.Value);
                _eFileTexasPartyTypeConfigurations[0].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasPartyTypeConfigurations[0].CaseType.ShouldBeEqualTo(_eFileTexasConfigurationType);
                _eFileTexasPartyTypeConfigurations[0].PartyType.ShouldBeEqualTo(SuitCaseEntityType.CoPlaintiff);

                _eFileTexasPartyTypeConfigurations[1].Code.ShouldBeEqualTo(_eFilingConfigurationModel.TaxWarrantPartyType.Codes[1].Code.Key);
                _eFileTexasPartyTypeConfigurations[1].Name.ShouldBeEqualTo(_eFilingConfigurationModel.TaxWarrantPartyType.Codes[1].Code.Value);
                _eFileTexasPartyTypeConfigurations[1].FilingType.ShouldBeEqualTo(EFileTexasFilingType.GetFor(_eFilingConfigurationModel.FilingType));
                _eFileTexasPartyTypeConfigurations[1].CaseType.ShouldBeEqualTo(_eFileTexasConfigurationType);
                _eFileTexasPartyTypeConfigurations[1].PartyType.ShouldBeEqualTo(SuitCaseEntityType.Lienholder);
            }
        }
    }
}
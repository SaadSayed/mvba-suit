'use strict';

describe('eFileConfigurationService.services.Directive.spec', function () {
    beforeEach(module('services.Http'));
    beforeEach(module('services.Data'));
    beforeEach(module('services.Repository'));
    beforeEach(module('services.Directive'));

    var scope, eFileConfig, eFileService, code, queryService;

    beforeEach(module('services.Directive', function ($provide) {
        queryService = jasmine.createSpyObj('queryService', ['get']);
        queryService.get.and.callFake(function () {
        });
        $provide.value('queryService', queryService);
    }));

    describe('when asked to clear configurations', function () {
        beforeEach(inject(function (_eFileConfigurationService_, $rootScope, _queryService_) {
            scope = $rootScope.$new();
            eFileService = _eFileConfigurationService_;
            queryService = _queryService_;

            code = {
                Key: "Key",
                Value: "Value"
            };

            code = eFileService.resetCode();

            eFileConfig = {
                FilerType: {
                    Code: code,
                    Values: [code]
                },
                CaseCategory: {
                    Code: code,
                    Values: [code]
                },
                CaseTypes: {
                    SuitCode: {
                        Code: code
                    },
                    TaxWarrantCode: {
                        Code: code
                    },
                    Values: [code]
                },
                RemedyType: {
                    Code: code,
                    Values: [code]
                },
                DamageAmountType: {
                    Codes: [{Code: code}],
                    Values: [code]
                },
                SuitPartyType: {
                    Codes: [{Code: code}],
                    Values: [code]
                },
                TaxWarrantPartyType: {
                    Codes: [{Code: code}],
                    Values: [code]
                },
                SuitFilingType: {
                    Codes: [{
                        Code: code,
                        DocumentType: {
                            Code: code,
                            Values: [code]
                        }
                    }],
                    Values: [code]
                },
                TaxWarrantFilingType: {
                    Codes: [{
                        Code: code,
                        DocumentType: {
                            Code: code,
                            Values: [code]
                        }
                    }],
                    Values: [code]
                }
            };
        }));

        it('should reset code with null Key Value pair', function () {
            var code = eFileService.resetCode();
            expect(code.Key).toBe(null);
            expect(code.Value).toBe(null);
        });

        it('should clear dependant items on court code change', function () {
            eFileService.clearOnCourtCodeChange(eFileConfig);

            expect(eFileConfig.FilerType.Code.Key).toBe(code.Key);
            expect(eFileConfig.FilerType.Code.Value).toBe(code.Value);
            expect(eFileConfig.FilerType.Values.length).toEqual(0);

            expect(eFileConfig.CaseCategory.Code.Key).toBe(code.Key);
            expect(eFileConfig.CaseCategory.Code.Value).toBe(code.Value);
            expect(eFileConfig.CaseCategory.Values.length).toEqual(0);
        });

        it('should clear dependant items on case category code change', function () {
            eFileService.clearOnCaseCategoryCodeChange(eFileConfig);

            expect(eFileConfig.CaseTypes.SuitCode.Code.Key).toBe(code.Key);
            expect(eFileConfig.CaseTypes.SuitCode.Code.Value).toBe(code.Value);
            expect(eFileConfig.CaseTypes.TaxWarrantCode.Code.Key).toBe(code.Key);
            expect(eFileConfig.CaseTypes.TaxWarrantCode.Code.Value).toBe(code.Value);
            expect(eFileConfig.CaseTypes.Values.length).toEqual(0);

            expect(eFileConfig.RemedyType.Code.Key).toBe(code.Key);
            expect(eFileConfig.RemedyType.Code.Value).toBe(code.Value);
            expect(eFileConfig.RemedyType.Values.length).toEqual(0);

            expect(eFileConfig.DamageAmountType.Codes[0].Code.Key).toBe(code.Key);
            expect(eFileConfig.DamageAmountType.Codes[0].Code.Value).toBe(code.Value);
            expect(eFileConfig.DamageAmountType.Values.length).toEqual(0);
        });

        it('should clear dependant items on suit case type code change', function () {
            eFileService.clearOnSuitCaseTypeCodeChange(eFileConfig);

            expect(eFileConfig.SuitPartyType.Codes[0].Code.Key).toBe(code.Key);
            expect(eFileConfig.SuitPartyType.Codes[0].Code.Value).toBe(code.Value);
            expect(eFileConfig.SuitPartyType.Values.length).toEqual(0);

            expect(eFileConfig.SuitFilingType.Codes[0].Code.Key).toBe(code.Key);
            expect(eFileConfig.SuitFilingType.Codes[0].Code.Value).toBe(code.Value);
            expect(eFileConfig.SuitFilingType.Values.length).toEqual(0);
            expect(eFileConfig.SuitFilingType.Codes[0].DocumentType.Code.Key).toBe(code.Value);
            expect(eFileConfig.SuitFilingType.Codes[0].DocumentType.Code.Value).toBe(code.Value);
            expect(eFileConfig.SuitFilingType.Codes[0].DocumentType.Values.length).toEqual(0);
        });

        it('should clear dependant items on tax warrant case type code change', function () {

            eFileService.clearOnTaxWarrantCaseTypeCodeChange(eFileConfig);

            expect(eFileConfig.TaxWarrantPartyType.Codes[0].Code.Key).toBe(code.Key);
            expect(eFileConfig.TaxWarrantPartyType.Codes[0].Code.Value).toBe(code.Value);
            expect(eFileConfig.TaxWarrantPartyType.Values.length).toEqual(0);

            expect(eFileConfig.TaxWarrantFilingType.Codes[0].Code.Key).toBe(code.Key);
            expect(eFileConfig.TaxWarrantFilingType.Codes[0].Code.Value).toBe(code.Value);
            expect(eFileConfig.TaxWarrantFilingType.Values.length).toEqual(0);
            expect(eFileConfig.TaxWarrantFilingType.Codes[0].DocumentType.Code.Key).toBe(code.Value);
            expect(eFileConfig.TaxWarrantFilingType.Codes[0].DocumentType.Code.Value).toBe(code.Value);
            expect(eFileConfig.TaxWarrantFilingType.Codes[0].DocumentType.Values.length).toEqual(0);
        });


        it('should clear document types on filing code change', function () {
            var documentType = eFileConfig.SuitFilingType.Codes[0];

            eFileService.clearOnFilingTypeCodeChange(documentType);

            expect(documentType.DocumentType.Code.Key).toBe(code.Key);
            expect(documentType.DocumentType.Code.Value).toBe(code.Value);
            expect(documentType.DocumentType.Values.length).toEqual(0);
        });
    });

    describe('when asked to check for error', function () {
        beforeEach(inject(function (_eFileConfigurationService_, $rootScope) {
            scope = $rootScope.$new();
            eFileService = _eFileConfigurationService_;
        }));

        it('should true if there is an error', function () {
            var property = {
                Alert: {
                    Type: 'danger'
                }
            };
            expect(eFileService.hasError(property)).toEqual(true);
        });

        it('should false if there is no error', function () {
            var property = {
                Alert: {
                }
            };
            expect(eFileService.hasError(property)).toEqual(false);
        });
    });
});

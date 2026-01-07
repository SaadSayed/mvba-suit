'use strict';

describe('eFileConfigCtrl.spec', function () {
    beforeEach(module('directives.iMPACT'));
    beforeEach(module('services.Repository'));
    beforeEach(module('services.Directive'));

    var scope, eFileConfig, eFileConfigurationService, populateService, data;

    beforeEach(function () {
        data = {
            CountyId: 1,
            StateCourtId: null,
            CourtCode: "key",
            FilingType: 'initial'
        };
        eFileConfig = {
            CountyId: data.CountyId,
            StateCourtId: data.StateCourtId,
            CaseCategoryCode: "categoryKey",
            FilingType: data.FilingType,
            CourtCode: {
                Code: {
                    Key: data.CourtCode,
                    Value: "value"
                }
            },
            CaseCategory: {
                Code: {
                    Key: data.CaseCategoryCode,
                    Value: "value"
                }
            }
        };
        eFileConfigurationService = jasmine.createSpyObj('eFileConfigurationService', ['clearOnCourtCodeChange', 'clearOnCaseCategoryCodeChange']);
        populateService = jasmine.createSpyObj('populateService', ['populate']);
    });

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();
        scope.item = eFileConfig;

        $controller('eFileConfigCtrl', {
            $scope: scope,
            eFileConfigurationService: eFileConfigurationService,
            populateService: populateService
        });
    }));

    describe('when asked to populate on court change', function () {
        it('should clear all the dependant fields and repopulate them', function () {
            scope.populateOnCourtChange();
            expect(eFileConfigurationService.clearOnCourtCodeChange).toHaveBeenCalledWith(scope.item);
            expect(populateService.populate).toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetFilerTypeCodes/', jasmine.any(Object), jasmine.any(Function));
            // expect(populateService.populate).toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetCaseCategories/', jasmine.any(Object), jasmine.any(Function));
        });

        it('should return if court code  is null', function () {
            scope.item.CourtCode = null;

            scope.populateOnCourtChange();
            expect(eFileConfigurationService.clearOnCourtCodeChange).toHaveBeenCalledWith(scope.item);
            expect(populateService.populate).not.toHaveBeenCalled();
            expect(populateService.populate).not.toHaveBeenCalled();
        });
    });

    describe('when asked to populate on case category code change for initial filing', function () {
        it('should clear all the dependant fields and repopulate them', function () {
            scope.populateOnCaseCategoryCodeChange();
            expect(eFileConfigurationService.clearOnCaseCategoryCodeChange).toHaveBeenCalledWith(scope.item);
            expect(populateService.populate).toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetCaseTypes/', jasmine.any(Object), jasmine.any(Function));
            // expect(populateService.populate).toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetRemedyTypes/', jasmine.any(Object), jasmine.any(Function));
            // expect(populateService.populate).toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetDamageAmountTypes/', jasmine.any(Object), jasmine.any(Function));
        });

        it('should return if case category code  is null', function () {
            scope.item.CaseCategory.Code = null;

            scope.populateOnCaseCategoryCodeChange();
            expect(eFileConfigurationService.clearOnCaseCategoryCodeChange).toHaveBeenCalledWith(scope.item);
            expect(populateService.populate).not.toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetCaseTypes/', jasmine.any(Object), jasmine.any(Function));
            expect(populateService.populate).not.toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetRemedyTypes/', jasmine.any(Object), jasmine.any(Function));
            expect(populateService.populate).not.toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetDamageAmountTypes/', jasmine.any(Object), jasmine.any(Function));
        });
    });

    describe('when asked to populate on case category code change for subsequent filing', function () {
        it('should clear all the dependant fields and repopulate them', function () {
            scope.item.StateCourtId = 4;

            scope.populateOnCaseCategoryCodeChange();
            expect(eFileConfigurationService.clearOnCaseCategoryCodeChange).toHaveBeenCalledWith(scope.item);
            expect(populateService.populate).toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetCaseTypes/', jasmine.any(Object), jasmine.any(Function));
            expect(populateService.populate).not.toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetRemedyTypes/', jasmine.any(Object), jasmine.any(Function));
            expect(populateService.populate).not.toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetDamageAmountTypes/', jasmine.any(Object), jasmine.any(Function));
        });
    });

    describe('when asked to reset court code', function () {
        it('should reset court code and clear all dependant fields', function () {
            scope.item.StateCourtId = 4;

            scope.populateOnCaseCategoryCodeChange();
            expect(eFileConfigurationService.clearOnCaseCategoryCodeChange).toHaveBeenCalledWith(scope.item);
            expect(populateService.populate).toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetCaseTypes/', jasmine.any(Object), jasmine.any(Function));
            expect(populateService.populate).not.toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetRemedyTypes/', jasmine.any(Object), jasmine.any(Function));
            expect(populateService.populate).not.toHaveBeenCalledWith(scope, '/EFileTexasCodes/GetDamageAmountTypes/', jasmine.any(Object), jasmine.any(Function));
        });
    });
});
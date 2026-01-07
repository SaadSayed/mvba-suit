'use strict';

describe('YearTotalsCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));
    beforeEach(module('services.Http'));

    var scope, yearTotals, editService, $httpBackend, printService, response, queryService;

    beforeEach(module('services.Repository', function () {
        yearTotals = {
            Jurisdiction: {
                Id: 34
            },
            Subjurisdictions: [],
            SelectedReportType: "jurisdiction",
            Insolvent: false,
            PropertyAccountTypes: [],
            Dataload: undefined
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function () {
            scope.item = yearTotals;
        });

        printService = jasmine.createSpyObj('printService', ['printItem']);

        queryService = jasmine.createSpyObj('queryService', ['post']);
        response = {
            data: []
        };
    }));

    beforeEach(inject(function ($controller, $rootScope, _$httpBackend_, _$q_) {
        scope = $rootScope.$new();
        $httpBackend = _$httpBackend_;

        var deferred = _$q_.defer();
        deferred.resolve(response);
        queryService.post.and.returnValue(deferred.promise);

        $controller('YearTotalsCtrl', { $scope: scope, editService: editService, printService: printService, queryService: queryService});

        expect(editService.getItem).toHaveBeenCalledWith(scope, '/YearTotals/New', 'Year Totals Report');
        expect(scope.item).toEqual(yearTotals);
    }));

    describe('when asked to generate year totals document', function () {
        it('should generate the document', function () {
            var data = {
                Jurisdiction: yearTotals.Jurisdiction,
                SelectedSubjurisdictions: yearTotals.Subjurisdictions.SelectedValues,
                SelectedReportType: yearTotals.SelectedReportType,
                Insolvent: yearTotals.Insolvent,
                PropertyAccountTypes: yearTotals.PropertyAccountTypes,
                Dataload: undefined
            };
            scope.generate();
            expect(printService.printItem).toHaveBeenCalledWith(scope, '/YearTotals/Generate', '/YearTotals/Download', data);
        });
    });

    describe('when asked to update subjurisdictions', function () {
        it('should get subjurisdictions for the selected jurisdiction', function () {
            var data = {
                Id: yearTotals.Jurisdiction.Id
            };
            scope.updateSubjurisdictions();
            expect(queryService.post).toHaveBeenCalledWith(scope, '/YearTotals/GetSubjurisdictionsForJurisdiction', data);
            expect(scope.item.Subjurisdictions).toEqual(response.data);
        });
    });
});
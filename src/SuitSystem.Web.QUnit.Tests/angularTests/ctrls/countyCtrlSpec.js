'use strict';

describe('CountysCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, county, counties, searchResults, listService;

    beforeEach(module('services.Repository', function () {
        counties = [
            {
                Id: 1
            },
            {
                Id: 2
            },
            {
                Id: 3
            }
        ];
        county = counties[0];
        searchResults = true;

        listService = jasmine.createSpyObj('listService', ['getItems', 'searchItem']);
        listService.getItems.and.callFake(function () {
            scope.items = counties;
        });
        listService.searchItem.and.returnValue(searchResults);

    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('CountiesCtrl', {
            $scope: scope,
            listService: listService
        });

        expect(listService.getItems).toHaveBeenCalledWith(scope, '/Counties/List', 'County List');
        expect(scope.items).toEqual(counties);
    }));

    describe('when asked to filter based on search term', function () {
        it('should filter county list', function () {
            var result = scope.searchFilter(county);
            expect(listService.searchItem).toHaveBeenCalledWith(scope, county);
            expect(result).toEqual(searchResults);
        });
    });
});

describe('CountyEditCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, county, routeParams, editService, saveService, queryService;

    beforeEach(module('services.Repository', function () {
        routeParams = {id: 5};

        county = {
            Id: routeParams.id,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        queryService = jasmine.createSpyObj('queryService', ['get']);
        saveService = jasmine.createSpyObj('saveService', ['updateItem']);
        editService.getItem.and.callFake(function () {
            scope.item = county;
        });
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('CountyEditCtrl', {
            $scope: scope,
            editService: editService,
            saveService: saveService,
            queryService: queryService,
            $routeParams: routeParams
        });
    }));

    describe('when asked to display a county', function () {
        it('should display county details', function () {
            expect(editService.getItem).toHaveBeenCalledWith(scope, '/Counties/Edit/' + routeParams.id, 'Edit County');
            expect(scope.item).toEqual(county);
            expect(scope.editEFileConfig).toEqual(false);
            expect(scope.editEFileConfigPartyType).toEqual(false);
            expect(scope.editEFileConfigFilingType).toEqual(false);
        });
    });
});

describe('CountyConfigureCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, configureCourt, editService, routeParams, flash, data, alert, rootScope;

    beforeEach(module('services.Repository', function () {
        routeParams = {id: 5};

        configureCourt = {
            Id: 0,
            Validation: {
                HasErrors: false
            },
            StateCourts: [
                data
            ],
            EFilingConfig: {
                StateCourtIds: []
            }
        };

        data = {
            Id: 0,
            Selected: false,
            CanConfigure: false,
            Value: 'County Court at Law'
        };

        alert = {
            Type: 'danger',
            Text: 'Please configure "' + data.Value + '" on State Court page before configuring on this page.'
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function () {
            scope.item = configureCourt;
        });

        flash = jasmine.createSpyObj('flash', ['onEvent']);
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        rootScope = $rootScope;
        scope = rootScope.$new();
        flash.onEvent.and.callFake(function () {
            rootScope.alert = alert;
        });

        $controller('CountyConfigureCtrl', {
            $scope: scope,
            editService: editService,
            $routeParams: routeParams,
            flash: flash
        });
    }));

    describe('when asked to display a county', function () {
        it('should display county details', function () {
            expect(editService.getItem).toHaveBeenCalledWith(scope, '/Counties/ConfigureCourts/' + routeParams.id, 'Configure Courts', jasmine.any(Function));
            expect(scope.item).toEqual(configureCourt);
            expect(scope.editEFileConfig).toEqual(false);
            expect(scope.editEFileConfigPartyType).toEqual(false);
            expect(scope.editEFileConfigFilingType).toEqual(false);
        });
    });

    describe('when asked to update courts', function () {
        it('should display a message id state court is selected and cannot be configured', function () {
            scope.item.StateCourt = {
                SelectedValues: [{
                    Id: 2,
                    Value: "Key"
                }]
            };
            scope.updateCourts();
            expect(scope.item.EFilingConfig.StateCourtIds.length).toEqual(1);
            expect(scope.item.EFilingConfig.StateCourtIds[0]).toEqual(2);
        });
    });
});

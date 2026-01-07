'use strict';

describe('StateCourtsCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, stateCourt, stateCourts, searchResults, listService, deleteService, postService;

    beforeEach(module('services.Repository', function () {
        stateCourts = [
            {
                Id: 1,
                Selected: false
            },
            {
                Id: 2,
                Selected: false
            },
            {
                Id: 3,
                Selected: false
            }
        ];
        stateCourt = stateCourts[0];
        searchResults = true;

        listService = jasmine.createSpyObj('listService', ['getItems', 'searchItem']);
        listService.getItems.and.callFake(function () {
            scope.items = stateCourts;
        });
        listService.searchItem.and.returnValue(searchResults);
        deleteService = jasmine.createSpyObj('deleteService', ['deleteItems']);
        postService = jasmine.createSpyObj('postService', ['post']);
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('StateCourtsCtrl', {
            $scope: scope,
            listService: listService,
            deleteService: deleteService,
            postService: postService
        });

        expect(listService.getItems).toHaveBeenCalledWith(scope, '/StateCourts/List', 'State Court List');
        expect(scope.items).toEqual(stateCourts);
    }));

    describe('when asked to delete stateCourts', function () {
        it('should delete items', function () {
            scope.deleteStateCourts();
            expect(deleteService.deleteItems).toHaveBeenCalledWith(scope, '/StateCourts/DeleteMultiple');
        });
    });

    describe('when asked to filter based on search term', function () {
        it('should filter state court list', function () {
            var result = scope.searchFilter(stateCourt);
            expect(listService.searchItem).toHaveBeenCalledWith(scope, stateCourt);
            expect(result).toEqual(searchResults);
        });
    });
});

describe('StateCourtEditCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, stateCourt, routeParams, editService, deleteService, saveService, county;

    beforeEach(module('services.Repository', function () {
        routeParams = {id: 5};
        county = {
            Id: 4,
            Selected: false
        };

        stateCourt = {
            Id: routeParams.id,
            Selected: false,
            Validation: {
                HasErrors: false
            },
            Counties: []
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function () {
            scope.item = stateCourt;
        });
        saveService = jasmine.createSpyObj('saveService', ['updateItem']);
        deleteService = jasmine.createSpyObj('deleteService', ['deleteItem']);
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('StateCourtEditCtrl', {
            $scope: scope,
            saveService: saveService,
            editService: editService,
            $routeParams: routeParams,
            deleteService: deleteService
        });
    }));

    describe('when asked to display a state court', function () {
        it('should display state court details', function () {
            expect(editService.getItem).toHaveBeenCalledWith(scope, '/StateCourts/Edit/' + routeParams.id, 'Edit State Court');
            expect(scope.item).toEqual(stateCourt);
        });
    });

    describe('when asked to update a state court ', function () {
        it('should update state court', function () {
            scope.saveStateCourt();
            expect(saveService.updateItem).toHaveBeenCalledWith(scope, '/StateCourts/Update', jasmine.any(Function));
        });
    });

    describe('when asked to delete state court', function () {
        it('should delete item', function () {
            scope.deleteStateCourt();
            expect(deleteService.deleteItem).toHaveBeenCalledWith(scope, '/StateCourts/Delete', '/stateCourts/');
        });
    });
});

describe('StateCourtNewCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, stateCourt, editService, saveService;

    beforeEach(module('services.Repository', function () {
        stateCourt = {
            Id: 0,
            Selected: false,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function () {
            scope.item = stateCourt;
        });

        saveService = jasmine.createSpyObj('saveService', ['createItem']);
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('StateCourtNewCtrl', {$scope: scope, saveService: saveService, editService: editService});

        expect(editService.getItem).toHaveBeenCalledWith(scope, '/StateCourts/New/', 'New State Court');
        expect(scope.item).toEqual(stateCourt);
    }));

    describe('when asked to save a state court ', function () {
        it('should create state court', function () {
            scope.saveStateCourt();
            expect(saveService.createItem).toHaveBeenCalledWith(scope, '/StateCourts/Save', 'stateCourt');
        });
    });
});

describe('StateCourtConfigureCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, stateCourt, editService, routeParams;

    beforeEach(module('services.Repository', function () {
        routeParams = {id: 5, countyId: 6};

        stateCourt = {
            Id: 0,
            Selected: false,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function () {
            scope.item = stateCourt;
        });
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('StateCourtConfigureCtrl', {$scope: scope, editService: editService, $routeParams: routeParams});
    }));

    describe('when asked to configure county court', function () {
        it('should display county court configuration details', function () {
            expect(editService.getItem).toHaveBeenCalledWith(scope, '/StateCourts/Configure/' + routeParams.countyId + '/' + routeParams.id, "eFiling Court Configuration");
            expect(scope.item).toEqual(stateCourt);
            expect(scope.editEFileConfig).toEqual(false);
            expect(scope.editEFileConfigPartyType).toEqual(false);
            expect(scope.editEFileConfigFilingType).toEqual(false);
        });
    });
});

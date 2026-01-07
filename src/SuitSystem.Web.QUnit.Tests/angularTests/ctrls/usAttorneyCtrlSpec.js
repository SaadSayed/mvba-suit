'use strict';

describe('USAttorneysCtrl.spec', function() {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, usAttorney, usAttorneys, searchResults, listService, deleteService, printService;

    beforeEach(module('services.Repository', function() {
        usAttorneys = [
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
        usAttorney = usAttorneys[0];
        searchResults = true;

        listService = jasmine.createSpyObj('listService', ['getItems', 'searchItem']);
        listService.getItems.and.callFake(function() {
            scope.items = usAttorneys;
        });
        listService.searchItem.and.returnValue(searchResults);

        deleteService = jasmine.createSpyObj('deleteService', ['deleteItems']);

        printService = jasmine.createSpyObj('printService', ['printItems']);
    }));

    beforeEach(inject(function($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('USAttorneysCtrl', { $scope: scope, listService: listService, deleteService: deleteService, printService: printService });

        expect(listService.getItems).toHaveBeenCalledWith(scope, '/USAttorneys/List', 'U.S. Attorney List');
        expect(scope.items).toEqual(usAttorneys);
    }));

    describe('when asked to delete usAttorneys', function() {
        it('should delete items', function() {
            scope.deleteUSAttorneys();
            expect(deleteService.deleteItems).toHaveBeenCalledWith(scope, '/USAttorneys/DeleteMultiple');
        });
    });

    describe('when asked to print labels', function() {
        it('should print labels', function() {
            scope.printUSAttorneys();
            expect(printService.printItems).toHaveBeenCalledWith(scope, '/USAttorneys/PrintLabels', '/USAttorneys/Download');
        });
    });

    describe('when asked to filter based on search term', function() {
        it('should filter usAttorney list', function() {
            var result = scope.searchFilter(usAttorney);
            expect(listService.searchItem).toHaveBeenCalledWith(scope, usAttorney);
            expect(result).toEqual(searchResults);
        });
    });
});

describe('USAttorneyEditCtrl.spec', function() {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, usAttorney, routeParams, editService, deleteService, saveService, printService;

    beforeEach(module('services.Repository', function () {
        routeParams = { id: 5 };

        usAttorney = {
            Id: routeParams.id,
            Selected: false,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function() {
            scope.item = usAttorney;
        });

        saveService = jasmine.createSpyObj('saveService', ['updateItem']);

        deleteService = jasmine.createSpyObj('deleteService', ['deleteItem']);

        printService = jasmine.createSpyObj('printService', ['printItem']);
    }));

    beforeEach(inject(function($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('USAttorneyEditCtrl', { $scope: scope, saveService: saveService, editService: editService, $routeParams: routeParams, deleteService: deleteService, printService: printService });

        expect(editService.getItem).toHaveBeenCalledWith(scope, '/USAttorneys/Edit/' + routeParams.id, 'Edit U.S. Attorney');
        expect(scope.item).toEqual(usAttorney);
    }));

    describe('when asked to update a usAttorney ', function() {
        it('should update usAttorney', function() {
            scope.saveUSAttorney();
            expect(saveService.updateItem).toHaveBeenCalledWith(scope, '/USAttorneys/Update');
        });
    });

    describe('when asked to delete usAttorney', function() {
        it('should delete item', function() {
            scope.deleteUSAttorney();
            expect(deleteService.deleteItem).toHaveBeenCalledWith(scope, '/USAttorneys/Delete', '/usAttorneys/');
        });
    });

    describe('when asked to print label', function() {
        it('should print label', function() {
            scope.printUSAttorney();
            expect(printService.printItem).toHaveBeenCalledWith(scope, '/USAttorneys/PrintLabel', '/USAttorneys/Download');
        });
    });
});

describe('USAttorneyNewCtrl.spec', function() {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, usAttorney, editService, saveService;

    beforeEach(module('services.Repository', function () {
        usAttorney = {
            Id: 0,
            Selected: false,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function() {
            scope.item = usAttorney;
        });

        saveService = jasmine.createSpyObj('saveService', ['createItem']);
    }));

    beforeEach(inject(function($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('USAttorneyNewCtrl', { $scope: scope, saveService: saveService, editService: editService });

        expect(editService.getItem).toHaveBeenCalledWith(scope, '/USAttorneys/New/', 'New U.S. Attorney');
        expect(scope.item).toEqual(usAttorney);
    }));

    describe('when asked to save a usAttorney ', function() {
        it('should create usAttorney', function() {
            scope.saveUSAttorney();
            expect(saveService.createItem).toHaveBeenCalledWith(scope, '/USAttorneys/Save', 'usAttorney');
        });
    });
});
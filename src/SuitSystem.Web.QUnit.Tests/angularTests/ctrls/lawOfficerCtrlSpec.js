'use strict';

describe('LawOfficersCtrl.spec', function() {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, lawOfficer, lawOfficers, searchResults, listService, deleteService, printService;

    beforeEach(module('services.Repository', function() {
        lawOfficers = [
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
        lawOfficer = lawOfficers[0];
        searchResults = true;

        listService = jasmine.createSpyObj('listService', ['getItems', 'searchItem']);
        listService.getItems.and.callFake(function() {
            scope.items = lawOfficers;
        });
        listService.searchItem.and.returnValue(searchResults);

        deleteService = jasmine.createSpyObj('deleteService', ['deleteItems']);

        printService = jasmine.createSpyObj('printService', ['printItems']);
    }));

    beforeEach(inject(function($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('LawOfficersCtrl', { $scope: scope, listService: listService, deleteService: deleteService, printService: printService });

        expect(listService.getItems).toHaveBeenCalledWith(scope, '/LawOfficers/List', 'Law Officer List');
        expect(scope.items).toEqual(lawOfficers);
    }));

    describe('when asked to delete lawOfficers', function() {
        it('should delete items', function() {
            scope.deleteLawOfficers();
            expect(deleteService.deleteItems).toHaveBeenCalledWith(scope, '/LawOfficers/DeleteMultiple');
        });
    });

    describe('when asked to print labels', function() {
        it('should print labels', function() {
            scope.printLawOfficers();
            expect(printService.printItems).toHaveBeenCalledWith(scope, '/LawOfficers/PrintLabels', '/LawOfficers/Download');
        });
    });

    describe('when asked to filter based on search term', function() {
        it('should filter lawOfficer list', function() {
            var result = scope.searchFilter(lawOfficer);
            expect(listService.searchItem).toHaveBeenCalledWith(scope, lawOfficer);
            expect(result).toEqual(searchResults);
        });
    });
});

describe('LawOfficerEditCtrl.spec', function() {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, lawOfficer, routeParams, editService, deleteService, saveService, printService;

    beforeEach(module('services.Repository', function () {
        routeParams = { id: 5 };

        lawOfficer = {
            Id: routeParams.id,
            Selected: false,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function() {
            scope.item = lawOfficer;
        });

        saveService = jasmine.createSpyObj('saveService', ['updateItem']);

        deleteService = jasmine.createSpyObj('deleteService', ['deleteItem']);

        printService = jasmine.createSpyObj('printService', ['printItem']);
    }));

    beforeEach(inject(function($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('LawOfficerEditCtrl', { $scope: scope, saveService: saveService, editService: editService, $routeParams: routeParams, deleteService: deleteService, printService: printService });

        expect(editService.getItem).toHaveBeenCalledWith(scope, '/LawOfficers/Edit/' + routeParams.id, 'Edit Law Officer', jasmine.any(Function));
        expect(scope.item).toEqual(lawOfficer);
    }));

    describe('when asked to update a lawOfficer ', function() {
        it('should update lawOfficer', function() {
            scope.saveLawOfficer();
            expect(saveService.updateItem).toHaveBeenCalledWith(scope, '/LawOfficers/Update');
        });
    });

    describe('when asked to delete lawOfficer', function() {
        it('should delete item', function() {
            scope.deleteLawOfficer();
            expect(deleteService.deleteItem).toHaveBeenCalledWith(scope, '/LawOfficers/Delete', '/lawOfficers/');
        });
    });

    describe('when asked to print label', function() {
        it('should print label', function() {
            scope.printLawOfficer();
            expect(printService.printItem).toHaveBeenCalledWith(scope, '/LawOfficers/PrintLabel', '/LawOfficers/Download');
        });
    });
});

describe('LawOfficerNewCtrl.spec', function() {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, lawOfficer, editService, saveService;

    beforeEach(module('services.Repository', function () {
        lawOfficer = {
            Id: 0,
            Selected: false,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function() {
            scope.item = lawOfficer;
        });

        saveService = jasmine.createSpyObj('saveService', ['createItem']);
    }));

    beforeEach(inject(function($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('LawOfficerNewCtrl', { $scope: scope, saveService: saveService, editService: editService });

        expect(editService.getItem).toHaveBeenCalledWith(scope, '/LawOfficers/New/', 'New Law Officer');
        expect(scope.item).toEqual(lawOfficer);
    }));

    describe('when asked to save a lawOfficer ', function() {
        it('should create lawOfficer', function() {
            scope.saveLawOfficer();
            expect(saveService.createItem).toHaveBeenCalledWith(scope, '/LawOfficers/Save', 'lawOfficer');
        });
    });
});
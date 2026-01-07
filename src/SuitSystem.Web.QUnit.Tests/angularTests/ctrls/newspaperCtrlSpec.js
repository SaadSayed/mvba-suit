'use strict';

describe('NewspapersCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, newspaper, newspapers, searchResults, listService, deleteService, printService;

    beforeEach(module('services.Repository', function () {
        newspapers = [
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
        newspaper = newspapers[0];
        searchResults = true;

        listService = jasmine.createSpyObj('listService', ['getItems', 'searchItem']);
        listService.getItems.and.callFake(function () {
            scope.items = newspapers;
        });
        listService.searchItem.and.returnValue(searchResults);

        deleteService = jasmine.createSpyObj('deleteService', ['deleteItems']);

        printService = jasmine.createSpyObj('printService', ['printItems']);
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('NewspapersCtrl', { $scope: scope, listService: listService, deleteService: deleteService, printService: printService });

        expect(listService.getItems).toHaveBeenCalledWith(scope, '/Newspapers/List', 'Newspaper List');
        expect(scope.items).toEqual(newspapers);
    }));

    describe('when asked to delete newspapers', function () {
        it('should delete items', function () {
            scope.deleteNewspapers();
            expect(deleteService.deleteItems).toHaveBeenCalledWith(scope, '/Newspapers/DeleteMultiple');
        });
    });

    describe('when asked to print labels', function () {
        it('should print labels', function () {
            scope.printNewspapers();
            expect(printService.printItems).toHaveBeenCalledWith(scope, '/Newspapers/PrintLabels', '/Newspapers/Download');
        });
    });

    describe('when asked to filter based on search term', function () {
        it('should filter newspaper list', function () {
            var result = scope.searchFilter(newspaper);
            expect(listService.searchItem).toHaveBeenCalledWith(scope, newspaper);
            expect(result).toEqual(searchResults);
        });
    });
});

describe('NewspaperEditCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, newspaper, routeParams, editService, deleteService, saveService, printService;

    beforeEach(module('services.Repository', function () {
        routeParams = { id: 5 };

        newspaper = {
            Id: routeParams.id,
            Selected: false,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function () {
            scope.item = newspaper;
        });

        saveService = jasmine.createSpyObj('saveService', ['updateItem']);

        deleteService = jasmine.createSpyObj('deleteService', ['deleteItem']);

        printService = jasmine.createSpyObj('printService', ['printItem']);
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('NewspaperEditCtrl', { $scope: scope, saveService: saveService, editService: editService, $routeParams: routeParams, deleteService: deleteService, printService: printService });

        expect(editService.getItem).toHaveBeenCalledWith(scope, '/Newspapers/Edit/' + routeParams.id, 'Edit Newspaper');
        expect(scope.item).toEqual(newspaper);
    }));

    describe('when asked to update a newspaper ', function () {
        it('should update newspaper', function () {
            scope.saveNewspaper();
            expect(saveService.updateItem).toHaveBeenCalledWith(scope, '/Newspapers/Update');
        });
    });

    describe('when asked to delete newspaper', function () {
        it('should delete item', function () {
            scope.deleteNewspaper();
            expect(deleteService.deleteItem).toHaveBeenCalledWith(scope, '/Newspapers/Delete', '/newspapers/');
        });
    });

    describe('when asked to print label', function () {
        it('should print label', function () {
            scope.printNewspaper();
            expect(printService.printItem).toHaveBeenCalledWith(scope, '/Newspapers/PrintLabel', '/Newspapers/Download');
        });
    });
});

describe('NewspaperNewCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, newspaper, editService, saveService;

    beforeEach(module('services.Repository', function () {
        newspaper = {
            Id: 0,
            Selected: false,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function () {
            scope.item = newspaper;
        });

        saveService = jasmine.createSpyObj('saveService', ['createItem']);
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('NewspaperNewCtrl', { $scope: scope, saveService: saveService, editService: editService });

        expect(editService.getItem).toHaveBeenCalledWith(scope, '/Newspapers/New/', 'New Newspaper');
        expect(scope.item).toEqual(newspaper);
    }));

    describe('when asked to save a newspaper ', function () {
        it('should create newspaper', function () {
            scope.saveNewspaper();
            expect(saveService.createItem).toHaveBeenCalledWith(scope, '/Newspapers/Save', 'newspaper');
        });
    });
});
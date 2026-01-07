'use strict';

describe('CommonServicePartiesCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, commonServiceParty, commonServiceParties, searchResults, listService, deleteService, printService;

    beforeEach(module('services.Repository', function () {
        commonServiceParties = [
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
        commonServiceParty = commonServiceParties[0];
        searchResults = true;


        listService = jasmine.createSpyObj('listService', ['getItems', 'searchItem']);
        listService.getItems.and.callFake(function () {
            scope.items = commonServiceParties;
        });
        listService.searchItem.and.returnValue(searchResults);

        deleteService = jasmine.createSpyObj('deleteService', ['deleteItems']);
        printService = jasmine.createSpyObj('printService', ['printItems']);
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('CommonServicePartiesCtrl', { $scope: scope, listService: listService, deleteService: deleteService, printService: printService });

        expect(listService.getItems).toHaveBeenCalledWith(scope, '/CommonServiceParties/List', 'Common Service Party List');
        expect(scope.items).toEqual(commonServiceParties);
    }));

    describe('when asked to delete commonServiceParties', function () {
        it('should delete items', function () {
            scope.deleteCommonServiceParties();
            expect(deleteService.deleteItems).toHaveBeenCalledWith(scope, '/CommonServiceParties/DeleteMultiple');
        });
    });

    describe('when asked to print labels', function () {
        it('should print labels', function () {
            scope.printCommonServiceParties();
            expect(printService.printItems).toHaveBeenCalledWith(scope, '/CommonServiceParties/PrintLabels', '/CommonServiceParties/Download');
        });
    });

    describe('when asked to filter based on search term', function () {
        it('should filter commonServiceParty list', function () {
            var result = scope.searchFilter(commonServiceParty);
            expect(listService.searchItem).toHaveBeenCalledWith(scope, commonServiceParty);
            expect(result).toEqual(searchResults);
        });
    });
});

describe('CommonServicePartyEditCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, commonServiceParty, routeParams, editService, deleteService, saveService, printService;

    beforeEach(module('services.Repository', function () {
        routeParams = { id: 5 };

        commonServiceParty = {
            Id: routeParams.id,
            Selected: false,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function () {
            scope.item = commonServiceParty;
        });

        saveService = jasmine.createSpyObj('saveService', ['updateItem']);

        deleteService = jasmine.createSpyObj('deleteService', ['deleteItem']);

        printService = jasmine.createSpyObj('printService', ['printItem']);
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('CommonServicePartyEditCtrl', { $scope: scope, saveService: saveService, editService: editService, $routeParams: routeParams, deleteService: deleteService, printService: printService });

        expect(editService.getItem).toHaveBeenCalledWith(scope, '/CommonServiceParties/Edit/' + routeParams.id, 'Edit Common Service Party');
        expect(scope.item).toEqual(commonServiceParty);
    }));

    describe('when asked to update a commonServiceParty ', function () {
        it('should update commonServiceParty', function () {
            scope.saveCommonServiceParty();
            expect(saveService.updateItem).toHaveBeenCalledWith(scope, '/CommonServiceParties/Update');
        });
    });

    describe('when asked to delete commonServiceParty', function () {
        it('should delete item', function () {
            scope.deleteCommonServiceParty();
            expect(deleteService.deleteItem).toHaveBeenCalledWith(scope, '/CommonServiceParties/Delete', '/commonServiceParties/');
        });
    });

    describe('when asked to print label', function () {
        it('should print label', function () {
            scope.printCommonServiceParty();
            expect(printService.printItem).toHaveBeenCalledWith(scope, '/CommonServiceParties/PrintLabel', '/CommonServiceParties/Download');
        });
    });
});

describe('CommonServicePartyNewCtrl.spec', function () {
    beforeEach(angular.mock.module('iMPACT.Controllers'));

    var scope, commonServiceParty, editService, saveService;

    beforeEach(module('services.Repository', function () {
        commonServiceParty = {
            Id: 0,
            Selected: false,
            Validation: {
                HasErrors: false
            }
        };

        editService = jasmine.createSpyObj('editService', ['getItem']);
        editService.getItem.and.callFake(function () {
            scope.item = commonServiceParty;
        });

        saveService = jasmine.createSpyObj('saveService', ['createItem']);
    }));

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();

        $controller('CommonServicePartyNewCtrl', { $scope: scope, saveService: saveService, editService: editService });

        expect(editService.getItem).toHaveBeenCalledWith(scope, '/CommonServiceParties/New/', 'New Common Service Party');
        expect(scope.item).toEqual(commonServiceParty);
    }));

    describe('when asked to save a commonServiceParty ', function () {
        it('should create commonServiceParty', function () {
            scope.saveCommonServiceParty();
            expect(saveService.createItem).toHaveBeenCalledWith(scope, '/CommonServiceParties/Save', 'commonServiceParty');
        });
    });
});
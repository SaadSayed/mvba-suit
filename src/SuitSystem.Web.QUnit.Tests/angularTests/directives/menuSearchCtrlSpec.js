'use strict';

describe('MenuSearchCtrl.spec', function () {
    beforeEach(module('directives.iMPACT'));
    beforeEach(module('services.Http'));

    var scope, navigate;

    beforeEach(inject(function ($controller, $rootScope) {
        scope = $rootScope.$new();
        spyOn(localStorage, 'getItem').and.returnValue('suit');
        navigate = jasmine.createSpyObj('navigate', ['to']);
        $controller('MenuSearchCtrl', { $scope: scope, $rootScope: $rootScope, navigate: navigate });
    }));

    describe('when set to default Search', function () {
        it('should set to suit search', function () {

            var searchType = 'case';
            scope.setDefaultSearch(searchType);
            expect(scope.SearchType).toEqual(searchType);
            expect(scope.SearchTerm).toEqual('');
            expect(scope.SearchPlaceholder).toEqual('Search Suits');
        });
    });

    describe('when set to bankruptcy Search', function () {
        it('should search for bankruptcies', function () {

            var searchType = 'bankruptcy';
            scope.setDefaultSearch(searchType);
            expect(scope.SearchType).toEqual(searchType);
            expect(scope.SearchTerm).toEqual('');
            expect(scope.SearchPlaceholder).toEqual('Search Bankruptcies');
        });
    });

    describe('when set to sale Search', function () {
        it('should search for sales', function () {

            var searchType = 'sale';
            scope.setDefaultSearch(searchType);
            expect(scope.SearchType).toEqual(searchType);
            expect(scope.SearchTerm).toEqual('');
            expect(scope.SearchPlaceholder).toEqual('Search Sales');
        });
    });

    describe('when set to setting Search', function () {
        it('should search for settings', function () {

            var searchType = 'setting';
            scope.setDefaultSearch(searchType);
            expect(scope.SearchType).toEqual(searchType);
            expect(scope.SearchTerm).toEqual('');
            expect(scope.SearchPlaceholder).toEqual('Search Settings');
        });
    });
});
'use strict';

describe('pageCtrl.spec', function () {
    beforeEach(module('directives.common'));
    beforeEach(module('services.Http'));

    var scope, $httpBackend;

    beforeEach(inject(function ($controller, $rootScope, _$httpBackend_) {
        scope = $rootScope.$new();
        $httpBackend = _$httpBackend_;

        $controller('pageCtrl', {$scope: scope});
    }));

    describe('when asked to set page size', function () {
        it('should be equal to specified page size if page size is stored in local storage', function () {
            spyOn(localStorage, 'getItem').and.callFake(function() {
                return 200;
            });

            scope.setPageSize();
            expect(scope.pageSize).toEqual(200);
        });

        it('should be equal to a page size of 100 if page size is not stored in local storage', function () {
            scope.setPageSize();
            expect(scope.pageSize).toEqual(100);
        });
    });

    describe('when asked to set total pages based on total record count', function () {
        it('should set total count and total pages', function () {
            scope.countUrl = '/EFileTexasFilings/TotalFilings/';
            var response = 370;
            scope.pageSize = 128;
            scope.totalCount = -1;

            scope.setTotalPages(370);

            expect(scope.totalCount).toEqual(370);
            expect(scope.totalPages).toEqual(3);
        });
    });

    describe('when asked to get records for the given page number', function () {
        it('should populate the page', function () {
            scope.pageUrl = "/EFileTexasFilings/Page/";
            scope.pageSize = 2;

            var pageUrl = scope.pageUrl + scope.pageSize + '/' + 0;
            var response = {
                List: [1, 2, 3],
                TotalCount: 5
            };
            $httpBackend.when('GET', pageUrl).respond(202, response);

            scope.getPage(0);
            $httpBackend.flush();

            expect(scope.list).toEqual(response.List);
            expect(scope.totalPages).toEqual(3);
        });

        it('should reset the total pages if end of the list is reached', function () {
            scope.pageUrl = "/EFileTexasFilings/Page/";
            scope.pageSize = 4;
            scope.totalPages = 3;
            var pageUrl = scope.pageUrl + scope.pageSize + '/' + 0;
            var response = {
                List: [1, 2, 3]
            };
            $httpBackend.when('GET', pageUrl).respond(202, response);

            scope.getPage(0);
            $httpBackend.flush();

            expect(scope.list).toEqual(response.List);
            expect(scope.totalPages).toEqual(1);
        });

        it('should return if the pageUrl is not set', function () {
            scope.pageUrl = "";
            scope.pageSize = 4;
            scope.totalPages = 3;
            var pageUrl = scope.pageUrl + scope.pageSize + '/' + 0;
            var response = {
                List: [1, 2, 3]
            };
            $httpBackend.when('GET', pageUrl).respond(202, response);

            scope.getPage(0);
            $httpBackend.verifyNoOutstandingRequest();
        });
    });

    describe('when asked to reset paging', function () {
        it('should set the pages from 0 to 8 if the current page is less than or equal to 4', function () {
            scope.totalPages = 15;
            scope.resetPaging(3);

            expect(scope.pages.length).toEqual(9);
            expect(scope.pages[0]).toEqual(0);
            expect(scope.pages[8]).toEqual(8);
        });

        it('should set the pages from 4 to 12 if the current page is equal to 8', function () {
            scope.totalPages = 15;
            scope.resetPaging(8);

            expect(scope.pages.length).toEqual(9);
            expect(scope.pages[0]).toEqual(4);
            expect(scope.pages[8]).toEqual(12);
        });


        it('should set the pages from 0 to 1 if the current page is equal to 1', function () {
            scope.totalPages = 2;
            scope.resetPaging(1);

            expect(scope.pages.length).toEqual(2);
            expect(scope.pages[0]).toEqual(0);
            expect(scope.pages[1]).toEqual(1);
        });
    });

    describe('when asked to go to next page', function () {
        it('should go to next page', function () {
            scope.totalPages = 4;
            scope.currentPage = 1;
            scope.pageUrl = "/EFileTexasFilings/Page/";
            scope.pageSize = 4;
            scope.List = [5, 6, 7, 8];
            var pageUrl = scope.pageUrl + scope.pageSize + '/' + 2;
            var response = {
                List: [1, 2, 3, 4]
            };
            $httpBackend.when('GET', pageUrl).respond(202, response);

            scope.nextPage();
            $httpBackend.flush();

            expect(scope.list).toEqual(response.List);
        });

        it('should not go to next page if on the last page', function () {
            scope.totalPages = 4;
            scope.currentPage = 3;
            scope.pageUrl = "/EFileTexasFilings/Page/";
            scope.pageSize = 4;
            scope.List = [5, 6, 7, 8];

            var pageUrl = scope.pageUrl + scope.pageSize + '/' + 4;
            var response = {
                List: [1, 2, 3, 4]
            };
            $httpBackend.when('GET', pageUrl).respond(202, response);

            scope.nextPage();

            expect(scope.list).not.toEqual(response.List);
        });
    });

    describe('when asked to go to previous page', function () {
        it('should go to next page', function () {
            scope.totalPages = 4;
            scope.currentPage = 3;
            scope.pageUrl = "/EFileTexasFilings/Page/";
            scope.pageSize = 4;
            scope.List = [5, 6, 7, 8];
            var pageUrl = scope.pageUrl + scope.pageSize + '/' + 2;
            var response = {
                List: [1, 2, 3, 4]
            };
            $httpBackend.when('GET', pageUrl).respond(202, response);

            scope.previousPage();
            $httpBackend.flush();

            expect(scope.list).toEqual(response.List);
        });

        it('should not go to previous page if on the first page', function () {
            scope.totalPages = 4;
            scope.currentPage = 0;
            scope.pageUrl = "/EFileTexasFilings/Page/";
            scope.pageSize = 4;
            scope.List = [5, 6, 7, 8];

            var pageUrl = scope.pageUrl + scope.pageSize + '/' + 0;
            var response = {
                List: [1, 2, 3, 4]
            };
            $httpBackend.when('GET', pageUrl).respond(202, response);

            scope.previousPage();

            expect(scope.list).not.toEqual(response.List);
        });
    });
});
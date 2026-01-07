'use strict';

describe('AddToBatch.spec', function () {
    beforeEach(module('iMPACT.Controllers'));
    beforeEach(module('directives.iMPACT'));
    beforeEach(module('services.Http'));

    var scope, response, queryService, flash, batchService;

    beforeEach(inject(function ($controller, $rootScope, _$q_) {
        scope = $rootScope.$new();
        scope.newBatch = {
            Name: "W1",
            IsDefault: true
        };
        response = {
            Batches: [ 'B1'],
            HasBatches: true,
            AddBatch: {},
            Alert: {
                Type: 'success'
            }
        };

        queryService = jasmine.createSpyObj('queryService', ['get', 'post', 'postWithValidation']);
        batchService = jasmine.createSpyObj('batchService', ['refreshBatches']);

        flash = jasmine.createSpyObj('flash', ['onEvent', 'isError']);
        flash.onEvent.and.callFake(function() {
        });

        flash.isError.and.callThrough();

        var deferred2 = _$q_.defer();
        deferred2.resolve(response);
        queryService.get.and.returnValue(deferred2.promise);

        $controller('addBatchCtrl', { $scope: scope, queryService: queryService, flash: flash, batchService: batchService });
    }));

    describe('when asked to create a batch', function () {
        it('should create a batch if validations pass', function () {
            scope.createBatch();
            expect(queryService.postWithValidation).toHaveBeenCalledWith(scope, '/Batches/Create', scope.newBatch, jasmine.any(Function));
        });
    });
});
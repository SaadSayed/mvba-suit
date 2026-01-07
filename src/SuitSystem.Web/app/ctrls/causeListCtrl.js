(function () {
    var causeList = function ($scope, $routeParams, editService, workingSetService, ajax, flash) {
        var url = '/CauseList/List/' + $routeParams.id;
        $scope.list = [];

        editService.getItem($scope, url, 'Cause List', function(response) {
            $scope.list = response.Items;
        });

        $scope.saveCauseList = function () {
            ajax.post('/CauseList/Update', $scope.item)
                .success(function (response) {
                    flash.onEvent(response.Alert);
                    $scope.item = response;
                    $scope.list = response.Items;
                });
        };

        $scope.updateCourtsForCounty = function(causeListItem) {
            workingSetService.updateCourtsForCounty($scope, $scope.item.FilingCounty.Id, causeListItem.CourtType, function(response) {
                causeListItem.CourtNumber = response;
            });
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('CauseListCtrl', causeList);
})();
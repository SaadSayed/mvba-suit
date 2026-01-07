angular.module('directives.iMPACT')
    .controller('nonMvbaAttorneyCtrl', function ($scope, ajax) {
        $scope.selectedAttorney = null;
        $scope.controls = {};
        $scope.searchMessage = {};

        $scope.addAttorneyFromSearchResults = function () {
            $scope.item = $scope.selectedAttorney;
            $scope.controls.closeModal();
        };

        $scope.searchForAttorneys = function () {
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.item.SearchName) && system.utilities.isUndefinedOrNullOrEmpty($scope.item.SearchBarNumber)) {
                $scope.item.SearchName = $scope.item.Name;
                $scope.item.SearchBarNumber = $scope.item.BarNumber;
            }
            var data = {
                SearchName: $scope.item.SearchName,
                SearchBarNumber: $scope.item.SearchBarNumber
            };
            $scope.searchMessage = {};
            $scope.attorneys = [];
            $scope.selectedAttorney = null;
            ajax.post('/AttorneyLookup/SearchAnswerAndPartyAttorneys', data).success(function (response) {
                $scope.attorneys = response.Items;
                $scope.searchMessage = response.Alert;
            });
        };

        $scope.selectAttorney = function (attorney) {
            $scope.selectedAttorney = attorney;
        };
    })
    .directive('nonMvbaAttorney', function () {
        return {
            restrict: 'EA',
            scope: {
                item: '=ngModel',
                title: '=',
                eFilingEnabledForCaseCounty: '='
            },
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/nonMvbaAttorney.tpl.html?' + window.impactVersion;
            },
            controller: 'nonMvbaAttorneyCtrl'
        };
    });

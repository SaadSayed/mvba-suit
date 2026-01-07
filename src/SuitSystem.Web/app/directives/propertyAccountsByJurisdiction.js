angular.module('directives.iMPACT')
    .directive('propertyAccountsByJurisdiction', function () {
        return {
            restrict: 'EA',
            scope: {
                list: '=list',
                selectOne: '=?'
            },
            templateUrl: function () {
                return '/app/directives/partials/propertyAccountsByJurisdiction.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.controls = {};

                scope.$watch('controls.selectedRecord', function() {
                    angular.forEach(scope.list, function(item) {
                        if (system.utilities.isUndefinedOrNull(scope.controls.selectedRecord) || item.EnterprisePropertyAccountId !== scope.controls.selectedRecord.EnterprisePropertyAccountId) {
                            item.Selected = false;
                        }
                    });
                });
            }
        }
    });
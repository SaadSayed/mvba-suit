angular.module('directives.iMPACT')
    .directive('suitData', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/suitData.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.isSuitCollapsed = false;

                scope.edit_suit_data = scope.is_new;
                scope.editSuitForm = function () {
                    scope.edit_suit_data = true;
                };

                scope.closeSuitForm = function () {
                    scope.edit_suit_data = false;
                };
            }
        }
    });

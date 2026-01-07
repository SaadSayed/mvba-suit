angular.module('directives.iMPACT')
    .directive('jurisdictionData', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/jurisdictionData.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.isJurisdictionCollapsed = false;

                scope.edit_jurisdiction_data = scope.is_new;
                scope.editJurisdictionForm = function () {
                    scope.edit_jurisdiction_data = true;
                };

                scope.closeJurisdictionForm = function () {
                    scope.edit_jurisdiction_data = false;
                };
            }
        }
    });

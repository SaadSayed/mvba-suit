angular.module('directives.iMPACT')
    .directive('mvbaData', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/mvbaData.tpl.html?' + window.impactVersion;
            },
            link: function(scope) {
                scope.isMvbaCollapsed = false;

                scope.edit_mvba_data = scope.is_new;
                scope.editMvbaForm = function() {
                    scope.edit_mvba_data = true;
                };

                scope.closeMvbaForm = function() {
                    scope.edit_mvba_data = false;
                };

                scope.getSelectedValues = function(values) {
                    return underscore.pluck(values, 'Value').toString();
                };
            }
        };
    });

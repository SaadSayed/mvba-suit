angular.module('directives.iMPACT')
    .directive('shareWorkingSet', function (flash, queryService, mapper, navigate) {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/shareWorkingSet.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.comment = null;
                scope.shareWorkingSetsWithUser = function () {
                    var data = mapper.formatServerSentData(scope.ShareWorkingSetsWithUser);
                    data.WorkingSetIds = [];
                    if (scope.assignList) {
                        scope.filteredItems.filter(function (item) {
                            if (item.Selected) {
                                data.WorkingSetIds.push(item.Id);
                            }
                        });
                    } else {
                        data.WorkingSetIds.push(scope.item.WorkingSet.Id);
                    }
                    if (scope.AssignWorkingSetsToUser !== null) {
                        data.User = scope.ShareWorkingSetsWithUser.User;
                        data.Comment = scope.ShareWorkingSetsWithUser.Comment;
                    }

                    queryService.postWithValidation(scope, '/WorkingSets/ShareWorkingSetsWithUser', data, function (response) {
                        if (flash.isSuccess(response)) {
                            flash.onEvent(response);
                            system.utilities.closeModal('shareWorkingSetsWithModal');
                        }
                    });
                };
            }
        }
    });
angular.module('directives.iMPACT')
    .directive('assignBatch', function (flash, queryService, batchService, mapper, navigate) {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/assignBatch.tpl.html?' + window.impactVersion;
            },
            link: function(scope) {
                scope.comment = null;
                scope.assignBatchesToUser = function() {
                    var data = mapper.formatServerSentData(scope.AssignBatchesToUser);
                    data.BatchIds = [];
                    if (scope.assignList) {
                        scope.filteredItems.filter(function(item) {
                            if (item.Selected) {
                                data.BatchIds.push(item.Id);
                            }
                        });
                    } else {
                        data.BatchIds.push(scope.item.Id);
                    }
                    if (scope.AssignBatchesToUser !== null) {
                        if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.AssignBatchesToUser.User) &&
                            system.utilities.isNotUndefinedOrNullOrEmpty(scope.AssignBatchesToUser.User
                                .SelectedValue)) {
                            data.UserKey = scope.AssignBatchesToUser.User.SelectedValue.Key;
                        }
                        data.Comment = scope.AssignBatchesToUser.Comment;
                    }

                    queryService.postWithValidation(scope,
                        '/Batches/AssignBatchesToUser',
                        data,
                        function(response) {
                            if (flash.isSuccess(response.Alert)) {
                                system.utilities.closeModal("assignBatchesToModal");
                                batchService.refreshBatches(response);
                                if (scope.assignList) {
                                    flash.onEvent(response.Alert);
                                } else {
                                    flash.onRedirect(response.Alert);
                                    navigate.to('/batches/');
                                }
                            }
                        });
                };
            }
        };
    });
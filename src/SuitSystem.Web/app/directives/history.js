angular.module('directives.iMPACT')
    .controller('historyCtrl', function ($scope, saveService, deleteService) {
        $scope.commentOperation = 'Add';

        $scope.saveComment = function () {
            var data = {
                Id: $scope.item.CommentId,
                EntityId: $scope.item.EntityId,
                Comment: $scope.item.Comment
            };
            saveService.updateItemWithDataAndReload($scope, '/'+ $scope.ctrl +'/SaveComment', data);
        };

        $scope.includeAll = function (filter) {
            if (filter.Key === 'all') {
                if (filter.Selected) {
                    $scope.item.Filters.forEach(function (x) {
                        if (x.Key !== 'all') {
                            x.Selected = true;
                        }
                    });
                }
            } else {
                var selected = true;
                $scope.item.Filters.forEach(function (x) {
                    if (x.Key !== 'all') {
                        selected = selected && x.Selected;
                    }
                });
                $scope.item.Filters.forEach(function (x) {
                    if (x.Key === 'all') {
                        x.Selected = selected;
                    }
                });
            }
        };

        $scope.filterEvents = function () {
            var filters = underscore.map(underscore.filter($scope.item.Filters, function (x) {
                return !x.Selected;
            }), function (y) {
                return y.Key;
            });
            var filteredEvents = $scope.item.Events;
            filters.forEach(function (category) {
                filteredEvents = underscore.filter(filteredEvents, function (x) {
                    return x.EventCategory !== category;
                });
            });
            $scope.filteredEvents = filteredEvents;
        };

        $scope.parseRequestDate = function (date) {
            return system.utilities.parseDate(date);
        };

        $scope.addNewComment = function () {
            $scope.commentOperation = 'Add';
        };

        $scope.editComment = function (item) {
            $scope.commentOperation = 'Edit';
            $scope.item.Comment = item.Comment;
            $scope.item.CommentId = item.Id;
        };

        $scope.deleteHistoryComment = function (commentItem) {
            var data = {
                Id: commentItem.Id,
                EntityId: $scope.item.EntityId
            };
            deleteService.deleteDataAndReload(data, '/'+ $scope.ctrl +'/DeleteComment');
        };

        $scope.showEvents = function (item) {
            item.ShowChildren = true;
            var filteredItems = underscore.filter($scope.item.Events, function (x) {
                return x.ParentKey === item.RollUpKey;
            });
            underscore.map(filteredItems, function (x) {
                x.Show = true;
            });
        };

        $scope.hideEvents = function (item) {
            item.ShowChildren = false;
            var filteredItems = underscore.filter($scope.item.Events, function (x) {
                return x.ParentKey === item.RollUpKey;
            });
            underscore.map(filteredItems, function (x) {
                x.Show = false;
            });
        };
    })
    .directive('history', function () {
        return {
            restrict: 'EA',
            replace: true,
            scope: {
                item: '=ngModel',
                ctrl: '=',
                filteredEvents: '='
            },
            templateUrl: function () {
                return '/app/directives/partials/history.tpl.html?' + window.impactVersion;
            },
            controller: 'historyCtrl'
        };
    });
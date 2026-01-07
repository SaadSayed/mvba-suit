angular.module('directives.iMPACT')
    .controller('propertyAccountHistoryCtrl', function ($scope, dataLoadService) {
        $scope.buttonTitle = "Show deleted comments";
        $scope.showDeletedComments = false;
        $scope.commentOperation = 'Add';

        $scope.toggleDeletedComments = function () {
            if ($scope.showDeletedComments) {
                $scope.showDeletedComments = false;
                $scope.buttonTitle = "Show deleted comments";
            } else {
                $scope.showDeletedComments = true;
                $scope.buttonTitle = "Hide deleted comments";
            }
        };

        $scope.saveComment = function () {
            $scope.item.History.AddComment.Request = $scope.item.Request;
            var url = $scope.item.History.AddComment.IsEdit ? '/Accounts/UpdateComment' : '/Accounts/CreateComment';
            var data = {
                EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId,
                Description: $scope.item.History.AddComment.Description,
                EventDate: $scope.item.History.AddComment.EventDate,
                ApplyToAllAccountsForThisOwner: $scope.item.History.AddComment.ApplyCommentToAllAccountsForThisOwner,
                Hash: $scope.item.History.AddComment.Hash
            };
            dataLoadService.save($scope, data, url, function () {
                dataLoadService.load($scope, $scope.item.Request);
                system.utilities.closeModal("addComment");
            });
        };

        $scope.addNewComment = function () {
            $scope.item.History.AddComment = {};
            $scope.item.History.AddComment.EventDate = $scope.item.History.CurrentDate;
            $scope.item.History.AddComment.IsEdit = false;
            $scope.commentOperation = 'Add';
        };

        $scope.editComment = function (historyItem) {
            $scope.item.History.AddComment = historyItem;
            $scope.item.History.AddComment.IsEdit = true;
            $scope.commentOperation = 'Edit';
        };

        $scope.deleteComment = function (historyItem) {
            historyItem.Request = $scope.item.Request;
            var data = {
                EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId,
                CreateDate: historyItem.CreateDate,
                Hash: historyItem.Hash
            };
            dataLoadService.save($scope, data, '/Accounts/DeleteComment', function () {
                dataLoadService.load($scope, $scope.item.Request);
            });
        };
    })
    .directive('propertyAccountHistory', function () {
        return {
            restrict: 'EA',
            scope: {
                item: '=ngModel'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/propertyAccountHistory.tpl.html?' + window.impactVersion;
            },
            controller: 'propertyAccountHistoryCtrl'
        };
    });
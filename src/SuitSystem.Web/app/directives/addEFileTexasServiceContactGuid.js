angular.module('directives.iMPACT')
    .controller('addEFileTexasServiceContactGuidCtrl', function ($rootScope, $scope, ajax) {
        $scope.controls = {};
        $scope.pageUrl = '/ServiceContact/ServiceContactSearch';
        $scope.selectedServiceContact = null;
        $scope.searchMessage = {};

        $scope.parseName = function() {
            var data = {
                Name: $scope.item.Name
            };

            ajax.post('/Defendants/ParseDefendantName', data).success(function (response) {
                $scope.item.SearchGivenName = response.GivenName;
                $scope.item.SearchSurname = response.Surname;
                $scope.searchForServiceContacts();
            });
        };

        $scope.clearEFilingServiceContact = function() {
            $scope.item.EFileTexasServiceContactEmail = null;
            $scope.item.EFileTexasServiceContactGuid = null;
            $scope.item.EFileTexasServiceContactLastUpdated = null;
        };

        $scope.searchForServiceContacts = function() {
            $scope.serviceContacts = [];
            var data = {
                GivenName: $scope.item.SearchGivenName,
                Email: $scope.item.SearchEmail,
                Surname: $scope.item.SearchSurname,
                FirmName: $scope.item.SearchFirmName
            };
            $scope.searchMessage = {};
            $scope.selectedServiceContact = null;
            ajax.post($scope.pageUrl, data).success(function (response) {
                $scope.serviceContacts = response.Items;
                $scope.searchMessage = response.Alert;
            });
        };

        $scope.selectServiceContact = function (serviceContact) {
            $scope.selectedServiceContact = serviceContact;
        };

        $scope.addServiceContactFromSearchResults = function() {
            $scope.item.EFileTexasServiceContactGuid = $scope.selectedServiceContact.EFileTexasServiceContactGuid;
            $scope.item.EFileTexasServiceContactEmail = $scope.selectedServiceContact.EFileTexasServiceContactEmail;
            $scope.item.EFileTexasServiceContactLastUpdated = $scope.selectedServiceContact.EFileTexasServiceContactLastUpdated;
            $scope.controls.closeModal();
        };
    })
    .directive('addEFileTexasServiceContactGuid', function () {
        return {
            restrict: 'EA',
            scope: {
                item: '=ngModel'
            },
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/addEFileTexasServiceContactGuid.tpl.html?' + window.impactVersion;
            },
            controller: 'addEFileTexasServiceContactGuidCtrl'
        };
    });
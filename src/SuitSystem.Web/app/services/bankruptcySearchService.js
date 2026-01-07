angular.module('services.Directive')
    .service('bankruptcySearchService', ['mapper', 'title', 'printService', 'queryService', 'flash', 'navigate', function (mapper, title, printService, queryService, flash, navigate) {
        return {
            reloadSearchPage: function(scope, pageTitle, homeUrl, searchUrl) {
                queryService.get(scope, homeUrl).then(function(response) {
                    title.set(pageTitle);
                    scope.item = response;
                });

                scope.pageUrl = searchUrl;
                scope.list = [];
                scope.showResults = false;
            },
            loadQueryPage: function(scope, pageTitle, homeUrl, searchUrl, query) {
                var self = this;
                queryService.get(scope, homeUrl).then(function(response) {
                    title.set(pageTitle);
                    scope.item = response;
                    scope.item.Query = query;
                    self.search(scope);
                });

                scope.pageUrl = searchUrl;
                scope.list = [];
                scope.showResults = false;
            },
            search: function(scope) {
                var data = mapper.formatServerSentData(scope.item);
                scope.$broadcast("search", // see $scope.$on("search" in page.js
                    data,
                    function(response) {
                        flash.clear();
                        $("#selectAllCases").prop("checked", false); // otherwise page redraws with only select-all checked
                        if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                            flash.onEvent(response.Alert);
                            return;
                        }
                        if (response.List.length === 1) {
                            if (scope.LoginName === 'vickie') {
                                navigate.to('/bankruptcy/' + response.List[0].Id);
                            } else {
                                navigate.toReact('/bankruptcy/' + response.List[0].Id);
                            }
                        }
                        scope.showResults = response.List.length > 0;
                        scope.item.ReturnResultsMessage = response.ReturnResultsMessage;
                    });
            },
            advancedSearch: function(scope) {
                var data = mapper.formatServerSentData(scope.item);
                scope.$broadcast("search", // see $scope.$on("search" in page.js
                    data,
                    function(response) {
                        flash.clear();
                        if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                            flash.onEvent(response.Alert);
                            return;
                        }
                        scope.showResults = response.List.length > 0;
                        scope.item.ReturnResultsMessage = response.ReturnResultsMessage;
                    });
            },
            getCheckedCases: function(scope) {
                var data = {
                    Cases: []
                };
                if (scope.item) {
                    angular.forEach(scope.list,
                        function(bankruptcyCase) {
                            if (bankruptcyCase.Selected) {
                                data.Cases.push(bankruptcyCase.Id);
                            }
                        });
                }
                return data;
            },
            downloadSelectedBankruptcies: function(scope, generateUrl, downloadUrl) {
                var self = this;
                var data = self.getCheckedCases(scope);
                printService.downloadDocument(scope, generateUrl, downloadUrl, data);
            },
            downloadAllBankruptcies: function(scope, generateUrl, downloadUrl) {
                var data = mapper.formatServerSentData(scope.item);
                printService.printItem(scope, generateUrl, downloadUrl, data);
            },
            clearResults: function() {
                scope.list = [];
            },
            updateCourtDistrictsForState: function(scope) {
                if (system.utilities.isUndefinedOrNull(scope.item.CourtState.SelectedValue) ||
                    system.utilities.isUndefinedOrNullOrEmpty(scope.item.CourtState.SelectedValue.Key)) {
                    scope.item.CourtDistrict.Values = {
                        SelectedValue: null,
                        Values: {}
                    };
                    scope.item.CourtDivision.Values = {
                        SelectedValue: null,
                        Values: {}
                    };
                    return;
                }

                var data = {
                    SelectedStateKey: scope.item.CourtState.SelectedValue.Key
                };

                queryService.post(scope, '/BankruptcyCase/GetCourtDistrictsForState', data).then(function(response) {
                    scope.item.CourtDistrict = response.CourtDistrict;
                    scope.item.CourtDivision = response.CourtDivision;
                });
            },
            updateCourtDivisionsForStateAndDistrict: function(scope) {
                var self = this;
                if (system.utilities.isUndefinedOrNull(scope.item.CourtDistrict.SelectedValue) ||
                    system.utilities.isUndefinedOrNullOrEmpty(scope.item.CourtDistrict.SelectedValue.Key)) {
                    self.updateCourtDistrictsForState(scope);
                    return;
                }
                var data = {
                    SelectedStateKey: scope.item.CourtState.SelectedValue.Key,
                    SelectedCourtDistrictKey: scope.item.CourtDistrict.SelectedValue.Key
                };

                queryService.post(scope, '/BankruptcyCase/GetCourtDivisionsForStateAndDistrict', data).then(
                    function(response) {
                        scope.item.CourtDivision = response.CourtDivision;
                    });
            }
        };
    }]);
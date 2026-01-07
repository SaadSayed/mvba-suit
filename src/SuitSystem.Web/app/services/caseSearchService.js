angular.module('services.Directive')
    .service('caseSearchService', ['mapper', 'title', 'printService', 'queryService', 'ajax', 'flash', 'navigate', function (mapper, title, printService, queryService, ajax, flash, navigate) {
        return {
            reloadSearchPage: function(scope, pageTitle, homeUrl, searchUrl) {
                queryService.get(scope, homeUrl).then(function(response) {
                    title.set(pageTitle);
                    scope.item = response;
                });

                scope.pageUrl = searchUrl;
                scope.showJudgmentTypes = false;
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
                scope.showJudgmentTypes = false;
                scope.list = [];
                scope.showResults = true;
            },
            getCheckedCases: function(scope) {
                var data = {
                    Cases: []
                };
                if (scope.item) {
                    angular.forEach(scope.list,
                        function(item) {
                            if (item.Selected) {
                                data.Cases.push(item.Id);
                            }
                        });
                }
                return data;
            },
            generateAndDownloadExport: function(scope, generateUrl, downloadUrl) {
                var data = mapper.formatServerSentData(scope.item);
                printService.printItem(scope, generateUrl, downloadUrl, data);
            },
            generateAndDownloadSelectedExport: function(scope, generateUrl, downloadUrl) {
                var self = this;
                var data = mapper.formatServerSentData(scope.item);
                data.Cases = self.getCheckedCases(scope).Cases;
                printService.printItem(scope, generateUrl, downloadUrl, data);
            },
            updateParties: function(scope) {
                var self = this;
                var data = self.getCheckedCases(scope);
                ajax.post('/search/UpdatePartiesForSelectedCases', data)
                    .success(function(response) {
                        flash.onEvent(response);
                    });
            },
            search: function(scope) {
                var data = mapper.formatServerSentData(scope.item);
                scope.$broadcast("search",  // see $scope.$on("search" in page.js
                    data,
                    function(response) {
                        scope.showResults = response.List.length > 0;
                        scope.item.ReturnResultsMessage = response.ReturnResultsMessage;
                        scope.uncheckSelectAll();
                        if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                            flash.onEvent(response.Alert);
                            return;
                        }
                        if (response.RedirectToCauseList) {
                            navigate.to('/causeList/' + response.List[0].CauseListControlNumber + '/edit');
                        }
                        if (response.List.length === 1) {
                            navigate.to('/suitCase/' + response.List[0].ControlNumber);
                        }
                    });
            },
            advancedSearch: function(scope) {
                var data = mapper.formatServerSentData(scope.item);
                scope.$broadcast("search", // see $scope.$on("search" in page.js
                    data,
                    function(response) {
                        scope.showResults = response.List.length > 0;
                        scope.item.ReturnResultsMessage = response.ReturnResultsMessage;
                        scope.uncheckSelectAll();
                        if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                            flash.onEvent(response.Alert);
                            return;
                        }
                    });
            },
            showSearchAndDownloadButtons: function(scope) {
                return scope.item !== undefined &&
                (
                    scope.item.Jurisdictions !== undefined && scope.item.Jurisdictions.SelectedValues.length > 0 ||
                        scope.item.Counties !== undefined && scope.item.Counties.SelectedValues.length > 0 ||
                        scope.item.Courts !== undefined && scope.item.Courts.SelectedValues.length > 0 ||
                        scope.item.CaseStatus !== undefined && scope.item.CaseStatus.SelectedValues.length > 0 ||
                        scope.item.AssignedLegalAssistant !== undefined && scope.item.AssignedLegalAssistant.SelectedValues.length > 0 ||
                        system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.FilingDateRangeFrom) ||
                        system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.FilingDateRangeTo) ||
                        system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.JudgmentDateRangeFrom) ||
                        system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.JudgmentDateRangeTo) ||
                        system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.CreateDateRangeFrom) ||
                        system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.CreateDateRangeTo) ||
                        system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.CitationDateRangeFrom) ||
                        system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.CitationDateRangeTo)
                );
            },
            clearResults: function(scope) {
                scope.list = [];
            },
            showJudgmentTypesBasedOnCaseStatus: function(scope) {
                var found = false;
                if (scope.item.CaseStatus.SelectedValues.length > 0) {
                    var selectedItems = underscore.pluck(scope.item.CaseStatus.SelectedValues, 'Key');
                    for (var i = 0; i < selectedItems.length; i++) {
                        if (underscore.contains(scope.item.JudgmentCaseStatus, selectedItems[i])) {
                            found = true;
                            break;
                        }
                    }
                }
                scope.showJudgmentTypes = found;
            }
        };
    }]);
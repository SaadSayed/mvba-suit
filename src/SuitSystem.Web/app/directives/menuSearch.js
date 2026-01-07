angular.module("directives.iMPACT")
    .controller("MenuSearchCtrl", function ($scope, $rootScope, navigate) {

        $scope.setDefaultSearch = function (searchType) {
            if (searchType === "bankruptcy") {
                $scope.SearchPlaceholder = "Search Bankruptcies";
                $scope.helperUrl = "";
                $scope.SearchType = searchType;
            }
            else if (searchType === "litigation" && ($rootScope.CanViewLitigation || $rootScope.CanChangeLitigation)) {
                $scope.SearchPlaceholder = "Search Litigation";
                $scope.helperUrl = "";
                $scope.SearchType = searchType;
            }
            else if (searchType === "sale") {
                $scope.SearchPlaceholder = "Search Sales";
                $scope.helperUrl = "/Sale/SearchHelp";
                $scope.SearchType = searchType;
            }
            else if (searchType === "setting") {
                $scope.SearchPlaceholder = "Search Settings";
                $scope.helperUrl = "/Setting/SearchHelp";
                $scope.SearchType = searchType;
            } else {
                // case "case" OR permission failed
                $scope.SearchPlaceholder = "Search Suits";
                $scope.helperUrl = "";
                $scope.SearchType = "case";
            }
            $scope.SearchTerm = "";
            $scope.SearchTerms = [];

            localStorage.setItem("defaultSearch", searchType);
        };

        var defaultSearch = localStorage.getItem("defaultSearch");
        defaultSearch = (defaultSearch === null || defaultSearch === undefined) ? "case" : defaultSearch;
        $scope.setDefaultSearch(defaultSearch);

        $scope.search = function() {
            var searchUrl = "";
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.SearchTerm)) {
                switch ($scope.SearchType) {
                    case "case":
                        searchUrl = "/caseSearch/" + encodeURIComponent($scope.SearchTerm);
                        break;
                    case "bankruptcy":
                        searchUrl = "/bankruptcySearch/" + encodeURIComponent($scope.SearchTerm);
                        break;
                    case "litigation":
                        searchUrl = "/litigationCaseSearch/" + encodeURIComponent($scope.SearchTerm);
                        break;
                    case "sale":
                        searchUrl = "/sales/" + encodeURIComponent($scope.SearchTerm);
                        break;
                    case "setting":
                        searchUrl = "/settings/" + encodeURIComponent($scope.SearchTerm);
                }
                navigate.to(searchUrl);
            }
        };
    })
    .directive("menuSearch", function () {
        return {
            restrict: "E",
            replace: true,
            templateUrl: function () {
                return "/app/directives/partials/menuSearch.tpl.html?" + window.impactVersion;
            },
            controller: "MenuSearchCtrl"
        }
    });
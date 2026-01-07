angular.module('directives.iMPACT')
    .controller('selectDocumentsCtrl', function ($routeParams, $scope, queryService, documentSelectionService  ) {
        $scope.documentSelection = {};
        $scope.selectedDocuments = {};
        $scope.displaySelection = "";
        $scope.generateSelection = "";
        $scope.enableConditionalSelection = false;
        $scope.documentSelectionType = "";
        $scope.display = 'select';

        $scope.getDocuments = function() {
            var jsonData = JSON.parse(localStorage.getItem('documentSelectedItems'));
            var selectedDocumentCategory = JSON.parse(localStorage.getItem('selectedDocumentCategory'));
            $scope.documentSelectionType = jsonData.EntityType;
            queryService.get($scope, '/DocumentSelection/GetSelectionTypeCategories/'+ $scope.documentSelectionType).then(function(response) {
                $scope.documentSelection = response;
                if (!system.utilities.isUndefinedOrNull(selectedDocumentCategory)) {
                    $scope.documentSelection.DocumentCategory.SelectedValue = selectedDocumentCategory;
                }
                $scope.setSelectedCategoryDocuments();
                documentSelectionService.setSelectedItems($scope, $routeParams.id);
                if ($scope.documentSelectionType === 'case') {
                    queryService.get($scope, '/Case/Edit/'+ $routeParams.id).then(function(response) {
                        if (response.SuitType.SelectedKey === 'intervention') {
                            $scope.selectedDocuments = underscore.reject($scope.selectedDocuments, function(item) {
                                return item.Key === 'petition' || item.Key === 'petitioncoverletter';
                            });
                        }
                    });
                }
            });
        };

        var disableSelective = function(document, key, alternateKey) {
            if (document.Key === key) {
                var alternate =underscore.find($scope.selectedDocuments, function(x) { return x.Key === alternateKey; });
                if (system.utilities.isNotUndefinedOrNullOrEmpty(alternate)) {
                    alternate.Selected = false;
                    alternate.disabled = document.Selected;
                }
            }
        };

        $scope.disableOthers = function(document) {
            if (document.DocumentCategory === 'newcasedocumenttype') {
                disableSelective(document, 'petition', 'intervention');
                disableSelective(document, 'intervention', 'petition');
            } else if (document.DocumentCategory === 'miscellaneousdocumenttype') {
                disableSelective(document, 'disclaimer', 'disclosure');
                disableSelective(document, 'disclosure', 'disclaimer');
            } else if (document.DocumentCategory === 'judgmentdocumenttype') {
                var key = 'motionandordertoretain';
                if (document.Key === key) {
                    angular.forEach($scope.selectedDocuments, function (item, $index) {
                        if (item.Key !== document.Key) {
                            $scope.selectedDocuments[$index].disabled = document.Selected;
                        }
                    });
                } else {
                    var motionDocument =underscore.find($scope.selectedDocuments, function(x) { return x.Key === key; });
                    var disabled = false;
                    angular.forEach($scope.selectedDocuments, function (item, $index) {
                        if (item.Key !== key && item.Selected) {
                            disabled = true;
                        }
                    });
                    motionDocument.disabled = disabled;
                }
            } else {
                angular.forEach($scope.selectedDocuments, function (item, $index) {
                    if (item.Key !== document.Key) {
                        $scope.selectedDocuments[$index].disabled = document.Selected;
                    }
                });
            }
        };

        $scope.anySelected = function() {
            return underscore.any($scope.selectedDocuments, function(i) { return i.Selected === true; });
        };

        $scope.setSelectedCategoryDocuments = function() {
            if (!system.utilities.isUndefinedOrNull($scope.documentSelection.DocumentCategories)) {
                for (var i = 0; i < $scope.documentSelection.DocumentCategories.length; i++) {
                    if ($scope.documentSelection.DocumentCategories[i].Category.Key === $scope.documentSelection.DocumentCategory.SelectedValue.Key) {
                        $scope.enableConditionalSelection = $scope.documentSelection.DocumentCategories[i].EnableConditionalSelection;
                        $scope.selectedDocuments = $scope.documentSelection.DocumentCategories[i].Documents;
                        $scope.displaySelection = $scope.documentSelection.DocumentCategories[i].DisplaySelection;
                        $scope.generateSelection = $scope.documentSelection.DocumentCategories[i].GenerateSelection;
                        break;
                    }
                }
            }
        };

        $scope.getDocuments();
    })
    .directive('selectDocuments', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function() {
                return '/app/directives/documentGeneration/partials/selectDocuments.tpl.html?' + window.impactVersion;
            },
            controller: 'selectDocumentsCtrl'
        };
    });
angular.module('services.Directive')
    .service('documentSelectionService', ['flash', 'title', 'queryService', 'ajax', 'navigate', function (flash, title, queryService, ajax, navigate) {
        return {
            generate: function (scope, url, pageTitle) {
                flash.clear();
                if (url.charAt(0) !== "/") {
                    url = "/" + url;
                }
                if (!system.utilities.isUndefinedOrNullOrEmpty(scope.item.Validation)) {
                    scope.validate(scope.item.ClassName, function () {
                        queryService.post2(scope, url, scope.item, function (response) {
                            if (response.CannotGenerateMoreDocuments) {
                                scope.showReturnToSelectDocuments = false;
                            }
                            scope.display = 'result';
                            title.set(pageTitle);
                            scope.title = pageTitle;
                            flash.onEvent(response.Alert);
                            scope.documentGenerationResults = response.DocumentTypeResults;
                            scope.hasEntity = response.HasEntity;
                        });
                    });
                }
            },
            getEditData: function (scope, id) {
                return {
                    EntityId: id,
                    EntityType: scope.documentSelection.EntityType,
                    DocumentCategory: scope.documentSelection.DocumentCategory.SelectedValue.Key,
                    DocumentTypes: underscore.pluck(underscore.filter(scope.selectedDocuments, function (i) {
                        return i.Selected === true;
                    }), 'Key'),
                    SelectedItems: scope.SelectedItemIds
                };
            },
            setSelectedItems: function (scope, id) {
                var jsonData = JSON.parse(localStorage.getItem('documentSelectedItems'));
                // == is used as it is a string to int match, so please don't change it or run re-sharper cleanup on this
                // noinspection EqualityComparisonWithCoercionJS
// ReSharper disable CoercedEqualsUsing
// ReSharper disable eqeqeq
                if (jsonData.EntityId == id && jsonData.EntityType == scope.documentSelectionType) {
// ReSharper restore eqeqeq
// ReSharper restore CoercedEqualsUsing
                    scope.SelectedItemIds = jsonData.SelectedItemIds;
                }
            },
            edit: function (scope, url, data, pageTitle) {
                flash.clear();
                if (url.charAt(0) !== "/") {
                    url = "/" + url;
                }
                queryService.post2(scope, url, data, function (response) {
                    scope.item = response;
                    scope.display = 'generate';
                    title.set(pageTitle);
                    scope.title = pageTitle;
                    flash.onError(response.Alert);

                    localStorage.removeItem('selectedDocumentCategory');
                    if (!system.utilities.isUndefinedOrNull(scope.documentSelection.DocumentCategory)) {
                        localStorage.setItem('selectedDocumentCategory', angular.toJson(scope.documentSelection.DocumentCategory.SelectedValue));
                    }
                });
            },
            selectDocuments: function(scope, selectedItems, url) {
                var data = {
                    EntityId: scope.item.Id,
                    EntityType: scope.item.EntityType,
                    SelectedItemIds: selectedItems
                };
                localStorage.removeItem('documentSelectedItems');
                localStorage.removeItem('selectedDocumentCategory');
                localStorage.setItem('documentSelectedItems', angular.toJson(data));

                ajax.post('/DocumentSelection/ValidateSelectionTypeCategories/', data)
                    .success(function (response) {
                        if (flash.isError(response)) {
                            flash.onEvent(response);
                        }
                        if (!flash.isError(response)) {
                            flash.onRedirect(response);
                            navigate.toUrl(url);
                        }
                    });
            },
            selectReleaseOfLisPendens: function(scope, selectedItems, id, url) {
                var data = {
                    IsReleaseOfLisPendens: true,
                    EntityId: id,
                    EntityType: scope.item.EntityType,
                    SelectedItemIds: selectedItems,
                    DocumentCategory: 'dismissalandreleasedocumenttype',
                    DocumentTypes: 'releaseoflispendens'
                };
                localStorage.removeItem('documentSelectedItems');
                localStorage.removeItem('selectedDocumentCategory');
                localStorage.setItem('documentSelectedItems', angular.toJson(data));

                navigate.toUrl(url);
            },
            editReleaseOfLisPendens: function(scope, title) {
                var self = this;
                var lisPendens = JSON.parse(localStorage.getItem('documentSelectedItems'));
                scope.SelectedItemIds = lisPendens.SelectedItemIds;
                var data = {
                    IsReleaseOfLisPendens: true,
                    EntityId: lisPendens.EntityId,
                    EntityType: lisPendens.EntityType,
                    DocumentCategory: lisPendens.DocumentCategory,
                    DocumentTypes: lisPendens.DocumentTypes,
                    SelectedItems: scope.SelectedItemIds
                };
                self.edit(scope, '/DismissalAndReleaseDocumentGeneration/Edit', data, title);
            }
        };
    }]);
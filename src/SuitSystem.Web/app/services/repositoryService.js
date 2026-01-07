angular.module('services.Repository')
    .service('printService', [
        'ajax', 'flash', '$window', '$q', function (ajax, flash, window, $q) {
            var downloadDocumentRunning = false;
            var printItemRunning = false;
            var printItemsRunning = false;
            function downloadFile(filePath) {
                var link = document.createElement('a');
                link.href = filePath;
                link.download = filePath.substr(filePath.lastIndexOf('/') + 1);
                document.body.appendChild(link);
                link.click();
                document.body.removeChild(link);
            }
            var canceler;
            return {
                cancelDownload: function() {
                    if (canceler !== undefined) {
                        canceler.resolve("cancel http request");
                    }
                },
                downloadDocument: function (scope, printUrl, downloadUrl, data, onSuccess) {
                    if (downloadDocumentRunning) {
                        return;
                    }
                    downloadDocumentRunning = true;
                    canceler = $q.defer();
                    ajax.post(printUrl, data)
                        .success(function (response) {
                            downloadDocumentRunning = false;
                            if (flash.isError(response)) {
                                flash.onEvent(response);
                            } else {
                                downloadFile(downloadUrl);
                            }
                            if (onSuccess !== undefined) {
                                onSuccess();
                            }
                        });
                },
                printItem: function (scope, printUrl, downloadUrl, params) {
                    if (ajax.hasPendingRequestForUrl(printUrl) || ajax.hasPendingRequestForUrl(downloadUrl)) {
                        return;
                    }
                    var data = system.utilities.isUndefinedOrNull(params) ? {
                        Id: scope.item.Id
                    } : params;
                    canceler = $q.defer();
                    if (printItemRunning) {
                        return;
                    }
                    printItemRunning = true;
                    ajax.post(printUrl, data)
                        .success(function (response) {
                            printItemRunning = false;
                            flash.onEvent(response);
                            if (flash.isError(response)) {
                                flash.onEvent(response);
                            } else if (downloadUrl !== null) {
                                downloadFile(downloadUrl);
                            }
                        });
                },
                printItems: function (scope, printUrl, downloadUrl) {
                    var data = {
                        ItemIds: []
                    };
                    scope.filteredItems.filter(function (item) {
                        if (item.Selected) {
                            data.ItemIds.push(item.Id);
                        }
                    });
                    if (printItemsRunning) {
                        return;
                    }
                    printItemsRunning = true;
                    canceler = $q.defer();
                    ajax.post(printUrl, data)
                        .success(function (response) {
                            printItemsRunning = false;
                            if (flash.isError(response)) {
                                flash.onEvent(response);
                            } else {
                                downloadFile(downloadUrl);
                            }
                        });
                }
            };
        }
    ])
    .service('saveService', [
        'ajax', 'mapper', 'flash', 'navigate', function (ajax, mapper, flash, navigate) {
            return {
                mapItem: function(data) {
                    var item = JSON.parse(JSON.stringify(data)); // deep copy
                    item = mapper.formatServerSentData(item); // clear ddl list values
                    return item;
                },
                validateItem: function(scope) {
                    if (!system.utilities.isUndefinedOrNullOrEmpty(scope.item.Validation)) {
                        scope.$broadcast('show-errors-on-submit');
                        if (scope.item.Validation.HasErrors) {
                            return false;
                        }
                    }
                    return true;
                },
                updateItemWithoutValidation: function (scope, updateUrl, onSuccess) {
                    var self = this;
                    var item = self.mapItem(scope.item);
                    ajax.post(updateUrl, item)
                        .success(function (response) {
                            if (flash.isError(response.Alert)) {
                                flash.onEvent(response.Alert);
                            } else if (flash.isError(response)) {
                                flash.onEvent(response);
                            } else {
                                scope.copyOfOriginal = JSON.parse(JSON.stringify(scope.item));
                                scope.$broadcast('reset-tracking', scope.item);
                                flash.onEvent(response);
                                if (!system.utilities.isUndefinedOrNullOrEmpty(onSuccess) &&
                                    (flash.isSuccess(response) || flash.isSuccess(response.Alert))) {
                                    onSuccess(response);
                                }
                            }
                        });
                },
                updateItem: function (scope, updateUrl, onSuccess) {
                    var self = this;
                    if (!system.utilities.isUndefinedOrNullOrEmpty(scope.item) && !system.utilities.isUndefinedOrNullOrEmpty(scope.item.Validation)) {
                        scope.validate(scope.item.ClassName, function () {
                            self.updateItemWithoutValidation(scope, updateUrl, onSuccess);
                        });
                    } else {
                        self.updateItemWithoutValidation(scope, updateUrl, onSuccess);
                    }
                },
                updateItemWithDataWithoutValidation: function (scope, updateUrl, data, onSuccess) {
                    ajax.post(updateUrl, data)
                        .error(function (data, status, error) {
                            if (flash.isError(data)) {
                                flash.onEvent(data);
                            }
                            console.log(data);
                        })
                        .success(function (response) {
                            if (flash.isError(response.Alert)) {
                                flash.onEvent(response.Alert);
                            } else if(flash.isError(response)) {
                                flash.onEvent(response);
                            } else {
                                scope.copyOfOriginal = JSON.parse(JSON.stringify(scope.item));
                                scope.$broadcast('reset-tracking', scope.item);
                                flash.onEvent(response);
                                if (!system.utilities.isUndefinedOrNullOrEmpty(onSuccess) && (flash.isSuccess(response) || flash.isSuccess(response.Alert))) {
                                    onSuccess(response);
                                }
                            }
                        });
                },
                updateItemWithData: function (scope, updateUrl, data, onSuccess) {
                    var self = this;
                    if (!system.utilities.isUndefinedOrNullOrEmpty(data.Validation)) {
                        scope.validate(data.ClassName, function () {
                            self.updateItemWithDataWithoutValidation(scope, updateUrl, data, onSuccess);
                        });
                    } else {
                        self.updateItemWithDataWithoutValidation(scope, updateUrl, data, onSuccess);
                    }
                },
                updateItemWithDataAndReload: function (scope, updateUrl, data, routePart, onSuccess) {
                    var self = this;
                    var onSuccess2 = function (response) {
                        if (flash.isError(response)) {
                            flash.onEvent(response);
                            if (!system.utilities.isUndefinedOrNullOrEmpty(onSuccess)) {
                                onSuccess();
                            }
                        } else {
                            if (!system.utilities.isUndefinedOrNullOrEmpty(routePart)) {
                                var id = response.Id || (response.Item && response.Item.Id);
                                if (id) {
                                    var url = '/' + routePart + '/' + id + '/edit';
                                    flash.onRedirect(response.Alert);
                                    navigate.to(url);
                                } else {
                                    console.warn("Could not find 'Id' in the response object.");
                                }
                            }
                            else {
                                navigate.reload();
                                flash.onRedirect(response);
                            }
                        }
                    };

                    if (!system.utilities.isUndefinedOrNullOrEmpty(data.Validation)) {
                        scope.validate(data.ClassName, function () {
                            self.updateItemWithDataWithoutValidation(scope, updateUrl, data, onSuccess2);
                        });
                    } else {
                        self.updateItemWithDataWithoutValidation(scope, updateUrl, data, onSuccess2);
                    }
                },
                updateItemAndReload: function (scope, updateUrl) {
                    var self = this;
                    var onSuccess = function (response) {
                        if (flash.isError(response)) {
                            flash.onEvent(response);
                        } else {
                            navigate.reload();
                            flash.onRedirect(response);
                        }
                    };

                    if (!system.utilities.isUndefinedOrNullOrEmpty(scope.item.Validation)) {
                        scope.validate(scope.item.ClassName, function () {
                            self.updateItemWithoutValidation(scope, updateUrl, onSuccess);
                        });
                    } else {
                        self.updateItemWithoutValidation(scope, updateUrl, onSuccess);
                    }
                },
                createItemWithoutValidation: function (scope, saveUrl, alternativeData, routePart, getRedirectUrl) {
                    var self = this;
                    var requestData = system.utilities.isUndefinedOrNullOrEmpty(alternativeData) ? self.mapItem(scope.item) : alternativeData;
                    ajax.post(saveUrl, requestData)
                        .error(function (data, status, error) {
                            console.log(data);
                        })
                        .success(function (response) {
                            scope.$broadcast('reset-tracking', scope.item);
                            if (flash.isError(response.Alert)) {
                                flash.onEvent(response.Alert);
                            } else if (flash.isError(response)) {
                                flash.onEvent(response);
                            } else {
                                /**
                                 * What is `response.UseKeyToEdit`? Why 'key' vs. 'id'? 
                                 * 
                                 * Answer: 
                                 * Some objects are stored with Keys (things in RavenDB) but most are stored with Ids (sql server).
                                 *  We've added Keys to sql server objects where we can but there are still things like: suit Defendant,
                                 *  Citation, Tract, TractPropertyAccount, and TaxRecords that don't have keys.
                                 * 
                                 * TODO: The front-end shouldn't need to know how data is stored in the backend. 
                                 * Response objects should have a common predictable shape. 
                                 * 
                                 * This is the response object interface. 
                                 * 
                                 * export interface SavedModelWithStringId {
                                 *      ParentId: string;
                                 *      Id: string;
                                 *      Key: string;
                                 *      Alert: Alert;
                                 *      UseKeyToEdit: boolean;
                                 * }
                                 */
                                var url;
                                var item = response;
                                if (!system.utilities.isUndefinedOrNullOrEmpty(response.Item)) {
                                    item = response.Item;
                                }
                                if (getRedirectUrl === undefined) {
                                    if (!system.utilities.isUndefinedOrNullOrEmpty(item) &&
                                        item.UseKeyToEdit) {
                                        var key = item.Key.toString();  // <-- It's not a string? The interface says it should be  a string!?
                                        url = '/' + routePart + '/' + key + '/edit';
                                    } else {
                                        var id = item.Id.toString(); // <-- This should be a string.
                                        var idx = id.indexOf('/'); // Why '/'?  if it has a / it could be a ravendb id i.e. WorkOrder/Foo
                                        if (idx !== -1) {
                                            id = id.substr(1 + idx);
                                        }
                                        url = '/' + routePart + '/' + id + '/edit';
                                    }
                                } else {
                                    url = getRedirectUrl(item);
                                }
                                flash.onRedirect(response.Alert);
                                navigate.to(url);
                            }
                        });
                },
                createItem: function (scope, saveUrl, routePart, getRedirectUrl) {
                    var self = this;
                    if (!system.utilities.isUndefinedOrNullOrEmpty(scope.item.Validation)) {
                        scope.validate(scope.item.ClassName, function () {
                            self.createItemWithoutValidation(scope, saveUrl, undefined, routePart, getRedirectUrl);
                        });
                    } else {
                        self.createItemWithoutValidation(scope, saveUrl, undefined, routePart, getRedirectUrl);
                    }
                },
                createItemWithData: function (scope, saveUrl, data, routePart, getRedirectUrl) {
                    var self = this;
                    if (!system.utilities.isUndefinedOrNullOrEmpty(scope.item.Validation)) {
                        scope.validate(scope.item.ClassName, function () {
                            self.createItemWithoutValidation(scope, saveUrl, data, routePart, getRedirectUrl);
                        });
                    } else {
                        self.createItemWithoutValidation(scope, saveUrl, data, routePart, getRedirectUrl);
                    }
                }
            };
        }
    ])
    .service('deleteService', [
        'ajax', 'navigate', 'flash', '$window', function (ajax, navigate, flash, $window) {
            return {
                deleteItem: function (scope, deleteUrl, redirectUrl) {
                    var data = {
                        Id: scope.item.Id
                    };
                    ajax.post(deleteUrl, data)
                        .success(function (response) {
                            if (flash.isError(response)) {
                                flash.onEvent(response);
                            } else {
                                flash.onRedirect(response);
                                navigate.to(redirectUrl);
                            }
                        });
                },
                deleteItemAspx: function (scope, deleteUrl, redirectUrl) {
                    var data = {
                        Id: scope.item.Id
                    };
                    ajax.post(deleteUrl, data)
                        .success(function (response) {
                            if (flash.isError(response)) {
                                flash.onEvent(response);
                            } else {
                                // flash.onRedirect(response);
                                $window.location.href = redirectUrl;
                            }
                        });
                },
                deleteItems: function (scope, deleteUrl, beforeMethod, onSuccess) {
                    var data = {
                        ItemIds: []
                    };
                    if (beforeMethod !== undefined) {
                        beforeMethod(data);
                    }
                    scope.filteredItems.filter(function (item) {
                        if (item.Selected) {
                            data.ItemIds.push(item.Id);
                        }
                    });
                    ajax.post(deleteUrl, data)
                        .success(function (response) {
                            flash.onEvent(response);
                            for (var i = scope.items.length - 1; i >= 0; i--) {
                                if (scope.items[i].Selected) {
                                    scope.items.splice(i, 1);
                                }
                            }
                            scope.$broadcast('un-check-select-all');
                            if (onSuccess !== undefined) {
                                onSuccess(response);
                            }
                        });
                },
                deleteItemsAndUpdate: function (scope, deleteUrl, onSuccess) {
                    var data = {
                        ItemIds: []
                    };

                    scope.filteredItems.filter(function (item) {
                        if (item.Selected) {
                            data.ItemIds.push(item.Id);
                        }
                    });
                    ajax.post(deleteUrl, data)
                        .success(function (response) {
                            flash.onEvent(response.Alert);
                            for (var i = scope.items.length - 1; i >= 0; i--) {
                                if (scope.items[i].Selected) {
                                    scope.items.splice(i, 1);
                                }
                            }
                            scope.$broadcast('un-check-select-all');
                            if (onSuccess !== undefined) {
                                onSuccess(response);
                            }
                        });
                },
                deleteDataAndReload: function (data, deleteUrl) {
                    ajax.post(deleteUrl, data)
                        .success(function (response) {
                            if (flash.isError(response)) {
                                flash.onEvent(response);
                            } else {
                                flash.onRedirect(response);
                                navigate.reload();
                            }
                        });
                }
            };
        }
    ])
    .service('deactivateService', [
        'ajax', 'navigate', 'flash', function (ajax, navigate, flash) {
            return {
                deactivateItem: function (scope, deactivateUrl) {
                    var data = {
                        Id: scope.item.Id
                    };
                    ajax.post(deactivateUrl, data)
                        .success(function (response) {
                            if (flash.isError(response)) {
                                flash.onEvent(response);
                            } else {
                                navigate.reload();
                                flash.onRedirect(response);
                            }
                        });
                },
                reactivateItem: function (scope, reactivateUrl) {
                    var data = {
                        Id: scope.item.Id
                    };
                    ajax.post(reactivateUrl, data)
                        .success(function (response) {
                            if (flash.isError(response)) {
                                flash.onEvent(response);
                            } else {
                                navigate.reload();
                                flash.onRedirect(response);
                            }
                        });
                }
            };
        }
    ])
    .service('listService', [
        'ajax', 'title', 'flash', function (ajax, title, flash) {
            return {
                getItems: function (scope, getUrl, pageTitle, onSuccess) {
                    title.set(pageTitle);

                    ajax.get(getUrl)
                        .error(function (data, status, error) {
                            console.log(data);
                        })
                        .success(function (response) {
                            if (flash.isError(response)) {
                                flash.onEvent(response);
                            }
                            if (!system.utilities.isUndefinedOrNullOrEmpty(response.Alert)) {
                                flash.onEvent(response.Alert);
                            }
                            scope.items = response.Items;
                            if (onSuccess !== undefined) {
                                onSuccess(response);
                            }
                        });
                },
                searchItem: function (scope, item) {
                    var exp = new RegExp(scope.searchTerm, 'i');
                    var searchResults = !scope.searchTerm;
                    for (var prop in item) {
                        if (prop === 'Id' || prop === '$$hashKey') {
                            continue;
                        }
                        var value = item[prop];
                        if (value !== true && value !== false) {
                            searchResults = searchResults || exp.test(value);
                        }
                    }
                    return searchResults;
                }
            };
        }
    ])
    .service('postService', [
        'ajax', 'flash', function (ajax, flash) {
            return {
                post: function (scope, postUrl, data) {
                    if (system.utilities.isUndefinedOrNullOrEmpty(data)) {
                        ajax.post(postUrl)
                            .success(function (response) {
                                flash.onEvent(response);
                            });
                    } else {
                        ajax.post(postUrl, data)
                            .success(function (response) {
                                flash.onEvent(response);
                            });
                    }
                }
            };
        }
    ])
    .service('populateService', [
        'flash', 'queryService', function (flash, queryService) {
            return {
                populate: function (scope, postUrl, data, assignTo) {
                    queryService.post(scope, postUrl, data).then(function (response) {
                        if (assignTo !== undefined) {
                            assignTo(response);
                        }
                        if (!system.utilities.isUndefinedOrNullOrEmpty(response.Alert) && flash.isError(response.Alert)) {
                            flash.onEvent(response.Alert);
                        }
                    });
                }
            };
        }
    ])
    .service('updateService', [
        'flash', 'queryService', function (flash, queryService) {
            return {
                update: function (scope, postUrl, data, assignTo) {
                    flash.clear();
                    var alert = "success";
                    queryService.post(scope, postUrl, data).then(function (response) {
                        if (system.utilities.isNotUndefinedOrNullOrEmpty(response.Alert)) {
                            flash.onEvent(response.Alert);
                            if (!flash.isError(response.Alert)) {
                                if (assignTo !== undefined) {
                                    assignTo(response);
                                }
                            }
                            alert = response.Alert.Type;
                        }
                        scope.$broadcast('update-status', alert);
                    });
                }
            };
        }
    ]);
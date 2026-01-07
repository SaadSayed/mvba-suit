angular.module('services.Directive')
    .service('fileUploadService', ['queryService', '$http', 'flash', 'saveService', '$window', 'navigate', function (queryService, $http, flash, saveService, $window, navigate) {
        return {
            uploadNewFile: function (scope, url1, url2) {
                if (system.utilities.isUndefinedOrNull(scope.uploadFile)) {
                    flash.onEvent(system.utilities.getErrorAlert('Please select a file before continuing'));
                    return;
                }

                if (!scope.uploadFile.type.includes('pdf') && !scope.uploadFile.type.includes('jpg') && !scope.uploadFile.type.includes('jpeg')) {
                    flash.onEvent(system.utilities.getErrorAlert('Only pdf, jpg, and jpeg are allowed'));
                    return;
                }
                if (scope.uploadFile.size > 20000000) {
                    flash.onEvent(system.utilities.getErrorAlert('File is larger than the maximum allowed size of 20 MB. Please reduce the size of the file before continuing'));
                    return;
                }

                if (system.utilities.isUndefinedOrNullOrEmpty(scope.item.AddNew.FileDescription)) {
                    var fileName = scope.uploadFile.name;
                    scope.item.AddNew.FileDescription = fileName.split('.')[0];
                }
                if (scope.item.AddNew.FileDescription.length >75) {
                    flash.onEvent(system.utilities.getErrorAlert("Description cannot be longer than 75 characters."));
                    return;
                }

                if (!system.utilities.isUndefinedOrNullOrEmpty(scope.item.AddNew.FileDescription) && system.utilities.checkInputForSpecialCharacters(scope.item.AddNew.FileDescription)) {
                    flash.onEvent(system.utilities.getErrorAlert("Special characters \\ / : * ? \" < > | % are not allowed."));
                    return;
                }
                scope.item.AddNew.FileName = scope.uploadFile.name;
                saveService.updateItemWithData(scope, url1, scope.item.AddNew, function (response) {
                    var form = new FormData();
                    form.append('file', scope.uploadFile);
                    form.append('key', response.Key);

                    $http.post(url2,
                        form,
                        {
                            withCredentials: true,
                            headers: { 'Content-Type': undefined },
                            transformRequest: angular.identity
                        }).then(function(response) {
                        if (flash.isSuccess(response.data)) {
                            flash.onRedirect(response.data);
                            navigate.reload();
                        } else {
                            flash.onEvent(response.data);
                        }
                    });
                });
            },
            downloadEntityFile: function(scope, item, entity, entityId, urlKey, url) {
                var data = {
                    Name: item.FileName,
                    Path: item.Url,
                    EntityType: entity,
                    EntityId: entityId
                };
                queryService.post2(scope, urlKey, data, function() {
                    $window.open(url, "_self");
                });
            },
            downloadFile: function(scope, item) {
                var data = {
                    Name: item.Name,
                    Path: item.Url,
                    FileType: item.FileType,
                    EntityType: scope.item.EntityType
                };
                queryService.post2(scope, '/FilesUpload/DownloadFile', data, function() {
                    $window.open('/FilesUpload/Download', "_self");
                });
            },
            downloadEFile: function(scope, id) {
                var data = {
                    Id: id
                };
                queryService.post2(scope, '/EFileTexasFilingEnvelopes/DownloadFile', data, function() {
                    $window.open('/EFileTexasFilingEnvelopes/Download', "_self");
                });
            },
            sortFiles: function (scope, url, data, after) {
                queryService.post(scope, url, data).then(function (response) {
                    if (!system.utilities.isUndefinedOrNullOrEmpty(response.Alert)) {
                        flash.onEvent(response.Alert);
                    }
                    scope.item.Files = response.Files;
                    after();
                });
            },
            updateUploadedFile: function (scope, item) {
                var data = {
                    Id: scope.item.Id,
                    EntityType: scope.item.EntityType,
                    File: item
                };
                if (system.utilities.isUndefinedOrNullOrEmpty(item.FileDescription)) {
                    var fileName = item.Name;
                    item.FileDescription = fileName.split('.')[0];
                }
                if (item.FileDescription.length > 75) {
                    flash.onEvent(system.utilities.getErrorAlert("Description cannot be longer than 75 characters."));
                    return;
                }

                queryService.post2(scope, '/FilesUpload/Update', data, function (response) {
                    flash.onRedirect(response);
                    navigate.reload();
                });
            },
            deleteUploadedFiles: function (scope) {
                var data = {
                    Id: scope.item.Id,
                    EntityType: scope.item.EntityType,
                    Files: []
                };
                scope.item.Files.filter(function (item) {
                    if (item.Selected) {
                        data.Files.push(item.Url);
                    }
                });

                queryService.post2(scope, '/FilesUpload/Delete', data, function (response) {
                    flash.onRedirect(response);
                    navigate.reload();
                });
            },
            updateEntityFile: function (scope, item, url) {
                queryService.post2(scope, url, item, function (response) {
                    flash.onRedirect(response);
                    navigate.reload();
                });
            },
            deleteEntityFiles: function (scope, data, url) {
                data.Files = [];
                scope.item.Files.filter(function (item) {
                    if (item.Selected) {
                        data.Files.push(item);
                    }
                });

                queryService.post2(scope, url, data, function (response) {
                    flash.onRedirect(response);
                    navigate.reload();
                });
            },
            uploadFile: function (scope, url1, url2) {
                var self = this;

                if (!scope.uploadFile.type.includes('pdf') && !scope.uploadFile.type.includes('application/vnd.openxmlformats-officedocument.wordprocessingml.document')) {
                    flash.onEvent(system.utilities.getErrorAlert('File Type is not allowed'));
                    return;
                }

                if (scope.uploadFile.size > 20000000) {
                    flash.onEvent(system.utilities.getErrorAlert('File is larger than the maximum allowed size of 20 MB. Please reduce the size of the file before continuing'));
                    return;
                }

                scope.item.AddNew.FileName = scope.uploadFile.name;
                saveService.updateItemWithData(scope, url1, scope.item.AddNew, function (response) {
                    var form = new FormData();
                    form.append('file', scope.uploadFile);
                    form.append('key', response.Key);

                    $http.post(url2,
                        form,
                        {
                            withCredentials: true,
                            headers: { 'Content-Type': undefined },
                            transformRequest: angular.identity
                        }).then(function(response) {
                        if (flash.isSuccess(response.data)) {
                            flash.onRedirect(response.data);
                            navigate.reload();
                        } else {
                            flash.onEvent(response.data);
                        }
                    });
                });
            }
        };
    }]);
(function () {
    var listEFilingEnvelopes = function ($scope, $routeParams, fileUploadService, editService, queryService) {
        var url = '/EFileTexasFilingEnvelopes/List/' + $routeParams.id;

        $scope.edit = function () {
            editService.getItem($scope, url, 'Case Filings');
        };

        $scope.downloadFile = function(item) {
            fileUploadService.downloadEFile($scope, item.LeadDocument.Id);
        };

        $scope.changeStatusToRejected = function (id) {
            $scope.changeStatus(id, '/EFileTexasFilingEnvelopes/ChangeStatusToRejected');
        };

        $scope.changeStatusToAccepted = function (id) {
            $scope.changeStatus(id, '/EFileTexasFilingEnvelopes/ChangeStatusToAccepted');
        };

        $scope.changeStatusToCancelled = function (id) {
            $scope.changeStatus(id, '/EFileTexasFilingEnvelopes/ChangeStatusToCancelled');
        };

        $scope.cancel = function (id) {
            $scope.changeStatus(id, '/EFileTexasFilingEnvelopes/Cancel');
        };

        $scope.refresh = function (id) {
            $scope.changeStatus(id, '/EFileTexasFilingEnvelopes/Refresh');
        };

        $scope.changeStatus = function (id, url) {
            var data = {
                Id: id
            };
            queryService.post($scope, url, data).then(function (response) {
                $scope.edit();
            });
        };

        $scope.edit();
    };

    var eFilingEnvelope = function ($scope, $routeParams, $window, editService, fileUploadService, deleteService, flash, navigate, $http, ajax, queryService, saveService) {
        $scope.envelopeId  = $routeParams.id;
        var url = '/EFileTexasFilingEnvelopes/Edit/' + $routeParams.id;
        var title = 'Edit Case Filing Envelope';
        $scope.addNewFiling = false;
        $scope.hasError = false;
        $scope.showAddAttachment = false;
        $scope.showOptionalServices = false;

        if (system.utilities.isUndefinedOrNullOrEmpty($routeParams.caseId)) {
            url = '/EFileTexasFilingEnvelopes/New/' + $routeParams.id;
            title = 'New Case Filing Envelope';
            $scope.addNewFiling = true;
        }

        editService.getItem($scope, url, title, function(response) {
            if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                $scope.hasError = true;
            }
        });

        $scope.setAddNewFiling = function() {
            $scope.addNewFiling = true;
        };

        $scope.refresh = function() {
            navigate.reload();
        };

        $scope.setAddAttachment = function(attachment) {
            $scope.attachment = attachment;
            $scope.updateDocumentTypes(attachment);
            $scope.showAddAttachment = true;
        };

        $scope.downloadFile = function(item) {
            fileUploadService.downloadEFile($scope, item.Id);
        };

        $scope.deleteEnvelope = function() {
            deleteService.deleteItem($scope, '/EFileTexasFilingEnvelopes/DeleteEnvelope', '/eFilingEnvelopes/'+$scope.item.CaseId);
        };

        $scope.submitEnvelope = function() {
            var data = {
                Id: $scope.envelopeId,
                ControlNumber: $scope.item.ControlNumber
            };
            queryService.post2($scope, '/EFileTexasFilingEnvelopes/SubmitEnvelope', data, function(response) {
                if (!flash.isError(response)) {
                    flash.onRedirect(response);
                    $scope.hasBeenSubmittedOrRejected = true;
                    navigate.to('/eFilingEnvelopes/'+ $scope.item.CaseId);
                }
            });
        };

        $scope.saveComment = function(filing) {
            var data = {
                Id: filing.Id,
                ControlNumber: $scope.item.ControlNumber,
                Reason: filing.Comments
            };
            queryService.post2($scope, '/EFileTexasFilingEnvelopes/UpdateFilingComment/', data);
        };

        $scope.deleteNonLeadDocument = function(documentId) {
            var data = {
                Id: documentId,
                ControlNumber: $scope.item.ControlNumber
            };
            queryService.post2($scope, '/EFileTexasFilingEnvelopes/DeleteNonLeadDocument/', data, function(response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };

        $scope.deleteDocumentFiling = function(documentId) {
            var data = {
                Id: documentId,
                ControlNumber: $scope.item.ControlNumber
            };
            queryService.post2($scope, '/EFileTexasFilingEnvelopes/DeleteDocumentFiling/', data, function(response) {
                flash.onRedirect(response);
                if ($scope.item.EFilings.length === 1) {
                    navigate.toUrl('/eFilingEnvelopes/' + $scope.item.CaseId);
                } else {
                    navigate.reload();
                }
            });
        };

        $scope.uploadNonLeadDocument = function() {
            if (!$scope.validateFile()) {
                return;
            }
            $scope.item.AddAttachment.FilingId = $scope.attachment.FilingId;
            $scope.item.AddAttachment.EFileTexasDocumentType = $scope.attachment.EFileTexasDocumentType;
            $scope.item.AddAttachment.FilingComponentCode = $scope.attachment.FilingComponentCode;
            saveService.updateItemWithData($scope, '/EFileTexasFilingEnvelopes/SaveNonLeadDocument', $scope.item.AddAttachment, function (response) {
                var form = new FormData();
                form.append('file', $scope.uploadFile);
                form.append('key', response.Key);

                $http.post('/EFileTexasFilingEnvelopes/UploadNonLeadDocument',
                    form,
                    {
                        withCredentials: true,
                        headers: { 'Content-Type': undefined },
                        transformRequest: angular.identity
                    }).then(function(response) {
                    var data = response.data;
                    if (flash.isSuccess(data)) {
                        $scope.attachment = null;
                        flash.onRedirect(data);
                        navigate.reload();
                    } else {
                        flash.onEvent(data);
                    }
                });
            });
        };

        $scope.uploadLeadDocument = function() {
            if (!$scope.validateFile()) {
                return;
            }
            saveService.updateItemWithData($scope, '/EFileTexasFilingEnvelopes/SaveLeadDocument', $scope.item.NewEFiling, function (response) {
                var form = new FormData();
                form.append('file', $scope.uploadFile);
                form.append('key', response.Key);

                $http.post('/EFileTexasFilingEnvelopes/UploadLeadDocument',
                    form,
                    {
                        withCredentials: true,
                        headers: { 'Content-Type': undefined },
                        transformRequest: angular.identity
                    }).then(function(response) {
                    var data = response.data;
                    if (flash.isSuccess(data.Alert)) {
                        if ($scope.item.Id === 0) {
                            flash.onRedirect(data.Alert);
                            navigate.toUrl('/eFilingEnvelope/' + $scope.item.CaseId + '/' + data.Id + '/edit');
                        } else {
                            flash.onRedirect(data.Alert);
                            navigate.reload();
                        }
                    } else {
                        flash.onEvent(data.Alert);
                    }
                });
            });
        };

        $scope.validateFile = function() {
            if (system.utilities.isUndefinedOrNull($scope.uploadFile)) {
                flash.onEvent(system.utilities.getErrorAlert('Please select a file before continuing'));
                return false;
            }
            var fileName = $scope.uploadFile.name.split('.')[0];
            if (system.utilities.isUndefinedOrNullOrEmpty(fileName)) {
                flash.onEvent(system.utilities.getErrorAlert('Please select a valid file name before continuing'));
                return false;
            }
            fileName = fileName.trim();
            if ($scope.uploadFile.type !== "application/pdf") {
                flash.onEvent(system.utilities.getErrorAlert('File must be a pdf.'));
                return false;
            }
            if (/fileName/i.test($scope.item.CauseNumber) || /fileName/i.test($scope.item.ControlNumber)) {
                flash.onEvent(system.utilities.getErrorAlert('File name must contain the control number ('+ $scope.item.ControlNumber +') or the cause number ('+ $scope.item.CauseNumber +').'));
                return false;
            }
            if ($scope.uploadFile.size > 20000000) {
                flash.onEvent(system.utilities.getErrorAlert('File is larger than the maximum allowed size. Please reduce the size of the file before continuing'));
                return false;
            }
            return true;
        };

        $scope.updateOptionalServices = function(legalDocument) {
            $scope.item.NewEFiling.Description = legalDocument.Value;
            if (!$scope.validateFile()) {
                return;
            }
            var data = {
                CaseId: $scope.item.CaseId,
                CourtCode: $scope.item.CourtCode,
                LegalDocument: legalDocument
            };
            queryService.post2($scope, '/EFileTexasFilingEnvelopes/OptionalServices/', data, function (response) {
                $scope.item.NewEFiling.OptionalServices = response.OptionalServices;
                $scope.showOptionalServices = response.OptionalServices.length > 0;
            });
        };

        $scope.updateDocumentTypes = function(model) {
            var data = {
                CaseId: $scope.item.CaseId,
                FilingId: model.FilingId
            };
            queryService.post2($scope, '/EFileTexasFilingEnvelopes/AttachmentDocumentTypes/', data, function (response) {
                $scope.item.AddAttachment.DocumentType = response.DocumentType;
            });
        };

        $scope.updateSubsequentFilingParticipant = function(model) {
            ajax.post('/EFileTexasFilingEnvelopes/UpdateSubsequentFilingParticipant/', model)
                .success(function (response) {
                    flash.onEvent(response);
                    if (flash.isError(response)) {
                        model.Selected = !model.Selected;
                    }
                });
        };

        $scope.updateServiceContact = function(model) {
            ajax.post('/EFileTexasFilingEnvelopes/UpdateServiceAttorney/', model)
                .success(function (response) {
                    flash.onEvent(response);
                    if (flash.isError(response)) {
                        model.Selected = !model.Selected;
                    } else {
                        $scope.refresh();
                    }
                });
        };

        $scope.addServiceContact = function () {
            var data = {
                EnvelopeId: $scope.item.Id,
                Name: $scope.item.ServiceContactName,
                Email: $scope.item.ServiceContactEmail
            };
            if (system.utilities.isUndefinedOrNullOrEmpty(data.Name)) {
                flash.onEvent(system.utilities.getErrorAlert('Please provide a name for the service contact.'));
                return;
            }
            if (system.utilities.isUndefinedOrNullOrEmpty(data.Email)) {
                flash.onEvent(system.utilities.getErrorAlert('Please provide an email address for the service contact.'));
                return;
            }
            ajax.post('/EFileTexasFilingEnvelopes/AddServiceContact/', data)
                .success(function (response) {
                    flash.onEvent(response);
                    if (flash.isError(response)) {
                        model.Selected = !model.Selected;
                    } else {
                        $scope.refresh();
                    }
                });
        };

        $scope.updateServiceType = function (model) {
            var data = {
                EnvelopeId: $scope.item.Id,
                SelectedServiceTypeKey: model.Key
            };
            ajax.post('/EFileTexasFilingEnvelopes/UpdateServiceType/', data)
                .success(function (response) {
                    flash.onEvent(response);
                    if (flash.isError(response)) {
                        model.Selected = !model.Selected;
                    }
                });
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('EFilingEnvelopesCtrl', listEFilingEnvelopes)
        .controller('EFilingEnvelopeCtrl', eFilingEnvelope);
})();
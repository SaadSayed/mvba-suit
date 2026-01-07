(function () {
    var listDataloads = function ($scope, queryService, title) {
        $scope.sort = {
            column: 'JurisdictionKey',
            descending: false
        };
        title.set("Dataload List");
        $scope.updateList = function() {
            var data =
            {
                SelectedJurisdiction: $scope.item.Jurisdiction,
                SearchTerm: $scope.searchTerm,
                IncludePurged: $scope.showPurged === true,
                IncludeInactive: $scope.includeInactive
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                data.SelectedJurisdiction = $scope.item.Jurisdiction;
            }

            queryService.post("Dataload List", '/Dataload/ListDataloads', data).then(function (response) {
                $scope.item.Items = response.Items;
                $scope.item.Jurisdictions = response.Jurisdictions;
            });
        };
        $scope.item = new Object();
        $scope.updateList();
//        editService.getItem($scope, '/Dataload/ListActiveDataloads', 'Dataload List');
    };

    var listDataloadFiles = function ($scope, editService, queryService) {
        $scope.sort = {
            column: 'FileName',
            descending: false
        };
        editService.getItem($scope, '/Dataload/ListFiles', 'Dataload Files');

        $scope.archiveDataloads = function () {
            var data =
            {
                Items: $scope.item.Items.filter(function(i) {
                    return i.Selected;
                })
            };
            queryService.post($scope, '/Dataload/ArchiveFiles', data).then(function(r2) {
                navigate.to("/dataloads/files");
            });
        };
    };

    var dataloadNewAccounts = function ($scope, $routeParams, editService, printService) {
        var url = '/Dataload/NewAccounts/' + $routeParams.file;
        editService.getItem($scope, url, 'Dataload - New Accounts');

        $scope.downloadNewAccountsList = function () {
            var data =
            {
                FileName: $scope.item.FileName
            };
            printService.downloadDocument($scope, '/Dataload/GenerateNewAccountsList', '/Dataload/DownloadNewAccountsList', data);
        };
    };

    var verifyMapoutDataload = function ($scope, $routeParams, $location, $timeout, queryService, editService, dataLoadService, flash, mapper) {
        var url = '/Dataload/Verify/' + $routeParams.id;
        $scope.onlyShowErrors = true;
        $scope.oldFileDateMessage = "";
        $scope.oldFileDateErrorMessage = "";
        $scope.oldDateReceivedMessage = "";
        $scope.oldDateReceivedErrorMessage = "";
        $scope.IsValidDate = false;

        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };
        editService.getItem($scope, url, 'Verify Mapout Dataload', function (response) {
            if (system.utilities.isNotUndefinedOrNullOrEmpty(response.DataloadFileDate)) {
                $scope.validateFileDate();
            }
        });

        $scope.getCurrentTimeAsString = function() {
            var d = new Date();
            return ('00' + (d.getMonth() + 1)).slice(-2) +
                '/' +
                ('00' + d.getDate()).slice(-2) +
                '/' +
                d.getFullYear() +
                ' ' +
                ('00' + d.getHours()).slice(-2) +
                ':' +
                ('00' + d.getMinutes()).slice(-2) +
                ':' +
                ('00' + d.getSeconds()).slice(-2);
        };

        $scope.createDataloadEvent = function () {
            $scope.item.PreVerifyErrorMessages = [];
            $scope.item.Sums = [];
            $scope.item.ErrorMessages = [];
            flash.clear();
            if (system.utilities.isUndefinedOrNull($scope.item.DataloadEventKey)) {
                var data = mapper.formatServerSentData($scope.item);
                data.PropertyTypeSums = [];
                data.SubjurisdictionSums = [];
                data.SumsAndCounts = [];
                data.SumsByYear = [];
                queryService.post($scope, '/Dataload/LoadDataload', data).then(function(r2) {
                    if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                        flash.onEvent(r2.Alert);
                    } else {
                        $scope.item.DataloadEventKey = r2.DataloadEventKey;
                        $scope.item.Log = r2.Log;
                        $scope.item.Status = r2.Status;
                        $scope.item.Log.push({
                            Name: 'Converting data',
                            StartTime: $scope.getCurrentTimeAsString(),
                            EndTime: null,
                            Status: 'Running...'
                        });
                        $scope.reloadDetails = $timeout($location.path('/dataload/' + $scope.item.DataloadEventKey + '/details'), 30000);
                    }
                });
            } else {
                $scope.reloadDetails = $timeout($location.path('/dataload/' + $scope.item.DataloadEventKey + '/details'), 30000);
            }
        };

        $scope.$on('$locationChangeStart', function(){
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            editService.getItem($scope, '/Dataload/ReVerify/' + $routeParams.id, 'Dataload Verify');
        };

        $scope.validateFileDate = function() {
            var result = dataLoadService.verifyDate($scope, $scope.item.DataloadFileDate);
            $scope.IsValidDate = result.IsValidDate;
            if (result.IsValidDate) {
                $scope.oldDataloadFileDateMessage = result.Message;
                $scope.oldDataloadFileDateErrorMessage = "";
            } else {
                $scope.oldDataloadFileDateErrorMessage = result.Message;
                $scope.oldDataloadFileDateMessage = "";
            }
        };

        $scope.validateReceivedDate = function() {
            var result = dataLoadService.verifyDate($scope, $scope.item.DateReceived);
            $scope.IsValidDate = result.IsValidDate;
            if (result.IsValidDate) {
                $scope.oldDateReceivedMessage = result.Message;
                $scope.oldDateReceivedErrorMessage = "";
            } else {
                $scope.oldDateReceivedErrorMessage = result.Message;
                $scope.oldDateReceivedMessage = "";
            }
        };
    };
    var detailsDataload = function ($scope, $routeParams, $timeout, queryService, editService, substantialListService, flash, navigate) {
        editService.getItem($scope, '/Dataload/Edit/' + $routeParams.id, 'Dataload Details');

        $scope.reloadDetailsWhileQueuedForLoad = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.DataloadEventKey) &&
                ($scope.item.Status === 'Queued for Load' || $scope.item.Status === 'Loading...')) {

                queryService.post($scope, '/Dataload/GetHistory', $scope.item).then(function(result) {
                    if (flash.isError(result.Alert) || flash.isWarning(result.Alert)) {
                        flash.onEvent(result.Alert);
                    } else {
                        $scope.item.Log = result.Log;
                        $scope.item.Status = result.Status;
                    }
                });
                $scope.reloadDetails = $timeout($scope.reloadDetailsWhileQueuedForLoad, 10000);
            }
        };

        $scope.downloadSubstantialList = function () {
            queryService.get($scope, '/SubstantialList/Index').then(function (response) {
                var fakeScope = {
                    "item": response
                };
                fakeScope.item.AmountType.SelectedValue = { "Key": "totaldue" };
                fakeScope.item.Jurisdiction = $scope.item.Jurisdiction;
                fakeScope.item.ExcludeAccountsNotSubjectToAttorneyFees = false;
                fakeScope.item.ExcludeNonDelinquentAccounts = false;
                fakeScope.item.SortBy = "SortByAccountNumber";
                fakeScope.item.IncludeZeroDueAccounts = true;
                substantialListService.downloadAccountExport(fakeScope);
            });
        };

        $scope.reloadDetails = $timeout($scope.reloadDetailsWhileQueuedForLoad, 10000);

        $scope.$on('$locationChangeStart', function(){
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.edit = function () {
            var url = "/dataload/" + $scope.item.DataloadEventKey + "/edit";
            navigate.to(url);
        };


        $scope.updateLogEntries = function() {
            if ($scope.includeFilteredLogEntries) {
                editService.getItem($scope,
                    '/Dataload/EditIncludeFilteredLogEntries/' + $routeParams.id,
                    'Dataload Details');
            } else {
                editService.getItem($scope, '/Dataload/Edit/' + $routeParams.id, 'Dataload Details');
            }
        };

        $scope.sendNotification = function() {
            system.utilities.closeModal('notify');
            queryService.post2($scope, '/Dataload/SendNotification', $scope.item);
        };

        $scope.purge = function () {
            queryService.post($scope, '/Dataload/Purge', $scope.item).then(function (result) {
                if (flash.isError(result.Alert) || flash.isWarning(result.Alert)) {
                    flash.onEvent(result.Alert);
                } else {
                    $scope.item.Status = result.Status;
                    navigate.reload();
                }
            });
        };

        $scope.putOnline = function () {
            queryService.post($scope, '/Dataload/PutOnline', $scope.item).then(function (result) {
                if (flash.isError(result.Alert) || flash.isWarning(result.Alert)) {
                    flash.onEvent(result.Alert);
                } else {
                    $scope.item.Status = result.Status;
                    navigate.reload();
                }
            });
        };
    };

    var editDataload = function ($scope, $routeParams, queryService, editService, flash, navigate) {
        var url = '/Dataload/Edit/' + $routeParams.id;
        $scope.onlyShowErrors = true;
        $scope.controls = {};
        $scope.edited = function () {
            $scope.edit = true;
        };

        editService.getItem($scope, url, 'Edit Dataload');

        $scope.save = function() {
            queryService.post($scope, '/Dataload/Save', $scope.item).then(function (result) {
                var url;
                if (flash.isSuccess(result) && result.Text.includes("renamed")) {
                    var lNum = $scope.item.DataloadEventKey.split('_')[0];
                    var year = new Date($scope.item.DataloadFileDate).getFullYear();
                    var version = $scope.item.DataloadFileName.slice(-1);
                    var newId = lNum + "_" + year + version;
                    url = "/dataload/" + newId + "/details";
                    flash.onRedirect(result);
                    navigate.to(url);
                } else {
                    flash.onEvent(result);
                    if (flash.isSuccess(result)) {
                        url = "/dataload/" + $scope.item.DataloadEventKey + "/details";
                        navigate.to(url);
                    }
                }
            });
        };
    };

    var dataloadPropertyTypeBaseTaxDifferences = function ($scope, $routeParams, editService) {
        $scope.onlyBaseTaxesThatIncreased = $scope.filtering = $routeParams.filter === 'true';
        var urlPart = $scope.onlyBaseTaxesThatIncreased ? 'Increases' : 'Differences';
        $scope.description = $scope.onlyBaseTaxesThatIncreased ? "increases" : "changes";
        var url = '/Dataload/PropertyTypeBaseTax' + urlPart + '/' + $routeParams.file + '|' + $routeParams.propertyType;
        $scope.searchFilter = function (record) {
            return !$scope.onlyBaseTaxesThatIncreased || record.BaseTaxDecimal > record.ExistingBaseTaxDecimal;
        };
        editService.getItem($scope, url, 'Dataload - Property Type ' + $routeParams.propertyType + ' Base Tax ' + urlPart);
    };

    var dataloadPropertyTypeOwnerDifferences = function ($scope, $routeParams, editService) {
        $scope.ignoreCaseOnlyDifferences = $scope.filtering = $routeParams.filter === 'true';
        $scope.searchFilter = function (record) {
            return !$scope.ignoreCaseOnlyDifferences || !record.CaseOnly;
        };
        var url = '/Dataload/PropertyTypeOwnerDifferences/' + $routeParams.file + '|' + $routeParams.propertyType;
        editService.getItem($scope, url, 'Dataload - Property Type ' + $routeParams.propertyType + ' Owner Differences');
    };

    var dataloadPropertyTypeLegalDescriptionDifferences = function ($scope, $routeParams, editService) {
        $scope.ignoreAcreageDifferences = $scope.filtering = $routeParams.filter === 'true';
        $scope.searchFilter = function (record) {
            if (!$scope.ignoreAcreageDifferences) {
                return true;
            }
            var existing = record.ExistingLegalDescription.replace(/[\d\.]+ AC/g, '').replace(/\s+/g, '');
            var file = record.LegalDescription.replace(/[\d\.]+ AC/g, '').replace(/\s+/g, '');
            return existing !== file;
        };

        var url = '/Dataload/PropertyTypeLegalDescriptionDifferences/' + $routeParams.file + '|' + $routeParams.propertyType;
        editService.getItem($scope, url, 'Dataload - Property Type ' + $routeParams.propertyType + ' Legal Description Differences');
    };

    var dataloadTaxYearBaseTaxDifferences = function ($scope, $routeParams, editService) {
        $scope.onlyBaseTaxesThatIncreased = $scope.filtering = $routeParams.filter === 'true';
        var urlPart = $scope.onlyBaseTaxesThatIncreased ? 'Increases' : 'Differences';
        $scope.description = $scope.onlyBaseTaxesThatIncreased ? "increases" : "changes";
        var url = '/Dataload/TaxYearBaseTax' + urlPart + '/' + $routeParams.file + '|' + $routeParams.taxYear;
        $scope.searchFilter = function (record) {
            return !$scope.onlyBaseTaxesThatIncreased || record.BaseTaxDecimal > record.ExistingBaseTaxDecimal;
        };
        editService.getItem($scope, url, 'Dataload - Tax Year ' + $routeParams.taxYear + ' Base Tax ' + urlPart);
    };

    var dataloadTaxYearOwnerDifferences = function ($scope, $routeParams, editService) {
        $scope.ignoreCaseOnlyDifferences = $scope.filtering = $routeParams.filter === 'true';
        $scope.searchFilter = function (record) {
            return !$scope.ignoreCaseOnlyDifferences || !record.CaseOnly;
        };
        var url = '/Dataload/TaxYearOwnerDifferences/' + $routeParams.file + '|' + $routeParams.taxYear;
        editService.getItem($scope, url, 'Dataload - Tax Year ' + $routeParams.taxYear + ' Owner Differences');
    };

    var dataloadTaxYearLegalDescriptionDifferences = function ($scope, $routeParams, editService) {
        $scope.ignoreAcreageDifferences = $scope.filtering = $routeParams.filter === 'true';
        $scope.searchFilter = function (record) {
            if (!$scope.ignoreAcreageDifferences) {
                return true;
            }
            var existing = record.ExistingLegalDescription.replace(/[\d\.]+ AC/g, '').replace(/\s+/g, '');
            var file = record.LegalDescription.replace(/[\d\.]+ AC/g, '').replace(/\s+/g, '');
            return existing !== file;
        };

        var url = '/Dataload/TaxYearLegalDescriptionDifferences/' + $routeParams.file + '|' + $routeParams.taxYear;
        editService.getItem($scope, url, 'Dataload - Tax Year ' + $routeParams.taxYear + ' Legal Description Differences');
    };

    var dataloadSubjurisdictionOwnerDifferences = function ($scope, $routeParams, editService) {
        $scope.ignoreCaseOnlyDifferences = $scope.filtering = $routeParams.filter === 'true';
        $scope.searchFilter = function (record) {
            return !$scope.ignoreCaseOnlyDifferences || !record.CaseOnly;
        };
        var url = '/Dataload/SubjurisdictionOwnerDifferences/' + $routeParams.file + '|' + $routeParams.subjurisdictionCode.replace('&', '_AMP_');
        editService.getItem($scope, url, 'Dataload - Subjurisdiction ' + $routeParams.subjurisdictionCode + ' Owner Differences');
    };

    var dataloadSubjurisdictionBaseTaxDifferences = function ($scope, $routeParams, editService) {
        $scope.onlyBaseTaxesThatIncreased = $scope.filtering = $routeParams.filter === 'true';
        var urlPart = $scope.onlyBaseTaxesThatIncreased ? 'Increases' : 'Differences';
        $scope.description = $scope.onlyBaseTaxesThatIncreased ? "increases" : "changes";
        var url = '/Dataload/SubjurisdictionBaseTax' + urlPart + '/' + $routeParams.file + '|' + $routeParams.subjurisdictionCode.replace('&', '_AMP_');
        $scope.searchFilter = function (record) {
            return !$scope.onlyBaseTaxesThatIncreased || record.BaseTaxDecimal > record.ExistingBaseTaxDecimal;
        };
        editService.getItem($scope, url, 'Dataload - Subjurisdiction ' + $routeParams.subjurisdictionCode + ' Base Tax '+urlPart);
    };

    var dataloadSubjurisdictionLegalDescriptionDifferences = function ($scope, $routeParams, editService) {
        $scope.ignoreAcreageDifferences = $scope.filtering = $routeParams.filter === 'true';
        $scope.searchFilter = function (record) {
            if (!$scope.ignoreAcreageDifferences) {
                return true;
            }
            var existing = record.ExistingLegalDescription.replace(/[\d\.]+ AC/g, '').replace(/\s+/g, '');
            var file = record.LegalDescription.replace(/[\d\.]+ AC/g, '').replace(/\s+/g, '');
            return existing !== file;
        };

        var url = '/Dataload/SubjurisdictionLegalDescriptionDifferences/' + $routeParams.file + '|' + $routeParams.subjurisdictionCode.replace('&', '_AMP_');
        editService.getItem($scope, url, 'Dataload - Subjurisdiction ' + $routeParams.subjurisdictionCode + ' Legal Description Differences');
    };

    var verifyGdsDataload = function ($scope, $routeParams, $timeout, queryService, title, flash, navigate, $window) {
        $scope.onlyShowErrors = true;
        title.set("Verify GDS Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromGds', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromGds',data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdateGdsCodes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id,
                    MaxTaxYearWanted: null
                };
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MaxTaxYearWanted) && $scope.item.MaxTaxYearWanted.length !== 4) {
                return;
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifyGds', $scope.item).then(function (r2) {
                $scope.item = r2;
            });
        };
        $scope.reverify();

        $scope.loadMappingCodeList = function () {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/' + $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };
    };

    var verifyMagnaDataload = function ($scope, $routeParams, $window, $timeout, queryService, title, flash, navigate) {
        $scope.onlyShowErrors = true;
        title.set("Verify MAGNA Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromMagna', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromMagna', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdateMagnaCodes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id,
                    MaxTaxYearWanted: null
                };
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MaxTaxYearWanted) && $scope.item.MaxTaxYearWanted.length !== 4) {
                return;
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifyMagna', $scope.item).then(function (r2) {
                $scope.item = r2;
            });
        };
        $scope.reverify();


        $scope.loadMappingCodeList = function() {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/'+ $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };
    };
    var verifySpindleMediaDataload = function ($scope, $routeParams, $window, $timeout, queryService, title, flash, navigate, printService) {
        $scope.onlyShowErrors = true;
        title.set("Verify Spindle Media Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile.SelectedValue)) {
                data.SplitAccountsFileName = $scope.item.SplitAccountsFile.SelectedValue.Key;
            }
            queryService.post($scope, '/Dataload/CreateMapoutFromSpindleMedia', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile.SelectedValue)) {
                data.SplitAccountsFileName = $scope.item.SplitAccountsFile.SelectedValue.Key;
            }
            queryService.post($scope, '/Dataload/CreateMapoutFromSpindleMedia', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdateSpindleMediaCodes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id,
                    MaxTaxYearWanted: null
                };
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MaxTaxYearWanted) && $scope.item.MaxTaxYearWanted.length !== 4) {
                return;
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifySpindleMedia', $scope.item).then(function (r2) {
                $scope.item = r2;
            });
        };

        $scope.reverify();
        
        $scope.loadMappingCodeList = function() {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/'+ $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };

        $scope.verifySplitAccountsFile = function () {
            $scope.item.Messages = []; // can be huge and break post
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile.SelectedValue)) {
                queryService.post($scope, '/Dataload/VerifySpindleMediaSplitAccountsFile', $scope.item).then(
                    function (alert) {
                        if (flash.isError(alert) || flash.isWarning(alert)) {
                            flash.onEvent(alert);
                        }
                    });
            }
        };

        $scope.refreshSplitAccountsFileList = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/GetSpindleMediaSplitAccountsFileList', $scope.item).then(
                function (item) {
                    $scope.item.SplitAccountsFile = item;
                });
        };

        $scope.downloadSplits = function () {
            var temp = $scope.item.Messages;
            $scope.item.Messages = []; // can be huge and break post
            printService.printItem($scope, '/Dataload/GenerateSpindleMediaSplits', '/Dataload/DownloadSpindleMediaSplits', $scope.item);
            $scope.item.Messages = temp;
        };
    };

    var verifySouthwestDataDataload = function ($scope, $routeParams, $window, $timeout, queryService, title, flash, navigate) {
        $scope.onlyShowErrors = true;
        title.set("Verify Southwest Data Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MapYear9999To) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MapYear9999To.SelectedValue)) {
                data.MapYear9999To = $scope.item.MapYear9999To.SelectedValue.Key;
            }
            queryService.post($scope, '/Dataload/CreateMapoutFromSouthwestData', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MapYear9999To) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MapYear9999To.SelectedValue)) {
                data.MapYear9999To = $scope.item.MapYear9999To.SelectedValue.Key;
            }
            queryService.post($scope, '/Dataload/CreateMapoutFromSouthwestData', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdateSouthwestDataCodes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id,
                    MaxTaxYearWanted: null
                };
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MaxTaxYearWanted) && $scope.item.MaxTaxYearWanted.length !== 4) {
                return;
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifySouthwestData', $scope.item).then(function (r2) {
                $scope.item = r2;
            });
        };
        $scope.reverify();

        $scope.loadMappingCodeList = function() {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/'+ $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };
    };
    var verifyAct1Dataload = function ($scope, $routeParams, $window, $timeout, queryService, title, flash, navigate) {
        $scope.onlyShowErrors = true;
        title.set("Verify ACT1 Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromAct1', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromAct1', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdateAct1Codes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id,
                    MaxTaxYearWanted: null
                };
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MaxTaxYearWanted) && $scope.item.MaxTaxYearWanted.length !== 4) {
                return;
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifyAct1', $scope.item).then(function (r2) {
                $scope.item = r2;
            });
        };
        $scope.reverify();

        $scope.loadMappingCodeList = function() {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/'+ $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };
    };
    var verifyPAndADataload = function ($scope, $routeParams, $window, $timeout, queryService, title, flash, navigate) {
        $scope.onlyShowErrors = true;
        title.set("Verify P&A Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromPAndA', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromPAndA', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdatePAndACodes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });


        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id,
                    MaxTaxYearWanted: null
                };
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MaxTaxYearWanted) && $scope.item.MaxTaxYearWanted.length !== 4) {
                return;
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifyPAndA', $scope.item).then(function (r2) {
                $scope.item = r2;
            });
        };
        $scope.reverify();

        $scope.loadMappingCodeList = function() {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/'+ $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };
    };
    var verifyCapitalAppraisalGroupDataload = function ($scope, $routeParams, $window, $timeout, queryService, flash, navigate, title) {
        $scope.onlyShowErrors = true;
        title.set("Verify Capital Appraisal Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromCapitalAppraisalGroup', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromCapitalAppraisalGroup', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdateCapitalAppraisalGroupCodes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id,
                    MaxTaxYearWanted: null
                };
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MaxTaxYearWanted) && $scope.item.MaxTaxYearWanted.length !== 4) {
                return;
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifyCapitalAppraisalGroup', $scope.item).then(function (r2) {
                $scope.item = r2;
            });
        };
        $scope.reverify();

        $scope.loadMappingCodeList = function() {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/'+ $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };
    };
    var verifyNetDataDataload = function ($scope, $routeParams, $window, $timeout, queryService, title, flash, navigate) {
        $scope.onlyShowErrors = true;
        title.set("Verify NetData Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromNetData', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            queryService.post($scope, '/Dataload/CreateMapoutFromNetData', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdateNetDataCodes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id,
                    MaxTaxYearWanted: null
                };
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.MaxTaxYearWanted) && $scope.item.MaxTaxYearWanted.length !== 4) {
                return;
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifyNetData', $scope.item).then(function (r2) {
                $scope.item = r2;
            });
        };
        $scope.reverify();

        $scope.loadMappingCodeList = function() {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/'+ $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };
    };
    var verifyTheSoftwareGroupDataload = function ($scope, $routeParams, $window, $timeout, queryService, printService, title, flash, navigate) {
        $scope.onlyShowErrors = true;
        title.set("Verify The Software Group Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile.SelectedValue)) {
                data.SplitAccountsFileName = $scope.item.SplitAccountsFile.SelectedValue.Key;
            }
            queryService.post($scope, '/Dataload/CreateMapoutFromTheSoftwareGroup', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile.SelectedValue)) {
                data.SplitAccountsFileName = $scope.item.SplitAccountsFile.SelectedValue.Key;
            }
            queryService.post($scope, '/Dataload/CreateMapoutFromTheSoftwareGroup', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdateTheSoftwareGroupCodes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                if ($scope.item.MaxTaxYearWanted.length !== 4) {
                    return;
                }
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id
                };
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifyTheSoftwareGroup', $scope.item).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }
                $scope.item = r2;
            });
       };

        $scope.reverify();

        $scope.verifySplitAccountsFile = function () {
            $scope.item.Messages = []; // can be huge and break post
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SplitAccountsFile.SelectedValue)) {
                queryService.post($scope, '/Dataload/VerifyTheSoftwareGroupSplitAccountsFile', $scope.item).then(
                    function(alert) {
                        if (flash.isError(alert) || flash.isWarning(alert)) {
                            flash.onEvent(alert);
                        }
                    });
            }
        };

        $scope.refreshSplitAccountsFileList = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/GetTheSoftwareGroupSplitAccountsFileList', $scope.item).then(
                function (item) {
                    $scope.item.SplitAccountsFile = item;
                });
        };

        $scope.loadMappingCodeList = function() {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/'+ $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };

        $scope.downloadSplits = function () {
            $scope.item.Messages = []; // can be huge and break post
            printService.printItem($scope, '/Dataload/GenerateTheSoftwareGroupSplits', '/Dataload/DownloadTheSoftwareGroupSplits', $scope.item);
        };
    };

    var verifyTrueAutomationDataload = function ($scope, $routeParams, $window, $timeout, queryService, flash, navigate, title) {
        $scope.onlyShowErrors = true;
        title.set("Verify True Automation Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SecondaryFile) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SecondaryFile.SelectedValue)) {
                data.SecondaryFileName = $scope.item.SecondaryFile.SelectedValue.Key;
            }
            queryService.post($scope, '/Dataload/CreateMapoutFromTrueAutomation', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SecondaryFile) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SecondaryFile.SelectedValue)) {
                data.SecondaryFileName = $scope.item.SecondaryFile.SelectedValue.Key;
            }
            queryService.post($scope, '/Dataload/CreateMapoutFromTrueAutomation', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdateTrueAutomationCodes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id
                };
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifyTrueAutomation', $scope.item).then(function(r2) {
                $scope.item = r2;
            });
        };
        $scope.reverify();

        $scope.loadMappingCodeList = function() {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/'+ $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };
    };
    var verifyMavsiDataload = function ($scope, $routeParams, $window, $timeout, queryService, flash, navigate, title) {
        $scope.onlyShowErrors = true;
        title.set("Verify Morgan Ad Valorem Services Inc. Dataload");
        $scope.filterPreVerifyErrorMessages = function (record) {
            return !$scope.onlyShowErrors || record.Severity === 'Error';
        };

        $scope.createMapoutAndArchiveFiles = function () {
            $scope.item.ArchiveFiles = true;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: true
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SecondaryFile) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SecondaryFile.SelectedValue)) {
                data.SecondaryFileName = $scope.item.SecondaryFile.SelectedValue.Key;
            }
            queryService.post($scope, '/Dataload/CreateMapoutFromMavsi', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };
        $scope.createMapoutButLeaveFiles = function () {
            $scope.item.ArchiveFiles = false;
            $scope.item.Messages = []; // can be huge and break post
            var data = {
                FileName: $scope.item.FileName,
                DataloadFileDate: $scope.item.DataloadFileDate,
                JurisdictionKey: $scope.item.JurisdictionKey,
                MaxTaxYearWanted: $scope.item.MaxTaxYearWanted,
                ArchiveFiles: false
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SecondaryFile) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SecondaryFile.SelectedValue)) {
                data.SecondaryFileName = $scope.item.SecondaryFile.SelectedValue.Key;
            }
            queryService.post($scope, '/Dataload/CreateMapoutFromMavsi', data).then(function (r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                } else {
                    var file = r2.DataloadFileName;
                    var url = "/dataload/" + file + "/mapout";
                    navigate.to(url);
                }
            });
        };

        $scope.saveCodeChanges = function () {
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/UpdateMavsiCodes', $scope.item).then(function(r2) {
                if (flash.isError(r2.Alert) || flash.isWarning(r2.Alert)) {
                    flash.onEvent(r2.Alert);
                }

                $scope.reverify();
            });
        };

        $scope.$on('$locationChangeStart', function () {
            $timeout.cancel($scope.reloadDetails);
        });

        $scope.reverify = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.Messages = [];
            } else {
                $scope.item = {
                    FileName: $routeParams.id
                };
            }
            $scope.item.Messages = []; // can be huge and break post
            queryService.post($scope, '/Dataload/VerifyMavsi', $scope.item).then(function(r2) {
                $scope.item = r2;
            });
        };
        $scope.reverify();

        $scope.loadMappingCodeList = function() {
            $window.open('/#/jurisdictionCodeMappers/' + $scope.item.Jurisdiction.SelectedValue.Key + '/' + $scope.item.ClientSoftwareType + '/'+ $scope.item.MappingCode.SelectedValue.Key + '/list', '_blank');
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('DataloadDetailsCtrl', detailsDataload)
        .controller('DataloadEditCtrl', editDataload)
        .controller('DataloadFilesCtrl', listDataloadFiles)
        .controller('DataloadNewAccountsCtrl', dataloadNewAccounts)
        .controller('DataloadPropertyTypeBaseTaxDifferencesCtrl', dataloadPropertyTypeBaseTaxDifferences)
        .controller('DataloadPropertyTypeLegalDescriptionDifferencesCtrl', dataloadPropertyTypeLegalDescriptionDifferences)
        .controller('DataloadPropertyTypeOwnerDifferencesCtrl', dataloadPropertyTypeOwnerDifferences)
        .controller('DataloadSubjurisdictionBaseTaxDifferencesCtrl', dataloadSubjurisdictionBaseTaxDifferences)
        .controller('DataloadSubjurisdictionLegalDescriptionDifferencesCtrl', dataloadSubjurisdictionLegalDescriptionDifferences)
        .controller('DataloadSubjurisdictionOwnerDifferencesCtrl', dataloadSubjurisdictionOwnerDifferences)
        .controller('DataloadTaxYearBaseTaxDifferencesCtrl', dataloadTaxYearBaseTaxDifferences)
        .controller('DataloadTaxYearLegalDescriptionDifferencesCtrl', dataloadTaxYearLegalDescriptionDifferences)
        .controller('DataloadTaxYearOwnerDifferencesCtrl', dataloadTaxYearOwnerDifferences)
        .controller('DataloadVerifyAct1Ctrl', verifyAct1Dataload)
        .controller('DataloadVerifyCapitalAppraisalGroupCtrl', verifyCapitalAppraisalGroupDataload)
        .controller('DataloadVerifyGdsCtrl', verifyGdsDataload)
        .controller('DataloadVerifyMagnaCtrl', verifyMagnaDataload)
        .controller('DataloadVerifyMavsiCtrl', verifyMavsiDataload)
        .controller('DataloadVerifyMapoutCtrl', verifyMapoutDataload)
        .controller('DataloadVerifyNetDataCtrl', verifyNetDataDataload)
        .controller('DataloadVerifyPAndACtrl', verifyPAndADataload)
        .controller('DataloadVerifySouthwestDataCtrl', verifySouthwestDataDataload)
        .controller('DataloadVerifySpindleMediaCtrl', verifySpindleMediaDataload)
        .controller('DataloadVerifyTheSoftwareGroupCtrl', verifyTheSoftwareGroupDataload)
        .controller('DataloadVerifyTrueAutomationCtrl', verifyTrueAutomationDataload)
        .controller('DataloadsCtrl', listDataloads)
        ;
})();
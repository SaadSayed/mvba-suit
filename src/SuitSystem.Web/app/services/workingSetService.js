angular.module('services.Data')
    .service('workingSetService', ['queryService', 'editService', 'flash', 'navigate', '$rootScope', 'ajax', function (queryService, editService, flash, navigate, $rootScope, ajax) {
        return {
            getSelectedWorkingSetCases: function (scope) {
                var data = {
                    WorkingSetId: scope.item.Id,
                    CaseIds: []
                };
                scope.item.Cases.filter(function (item) {
                    if (item.Selected) {
                        data.CaseIds.push(item.Id);
                    }
                });
                return data;
            },
            addToWorkingSet: function (scope, data, reload) {
                var self = this;
                queryService.post(scope, '/WorkingSets/AddToWorkingSet', data).then(function (response) {
                    if (reload) {
                        flash.onRedirect(response.Alert);
                        navigate.reload();
                    }
                    flash.onEvent(response.Alert);
                    angular.forEach(data.CaseIds, function (item) {
                        item.ErrorAddingToWS = '';
                        if (item.Selected) {
                            if (system.utilities.isUndefinedOrNullOrEmpty(item.WorkingSets)) {
                                item.WorkingSets = [];
                            }
                            var foundItem = underscore.find(item.WorkingSets, function (workingSetName) {
                                return workingSetName === workingSet.Name;
                            });
                            angular.forEach(response.ErrorCaseIds, function (caseId) {
                                if (caseId === item.Id) {
                                    item.ErrorAddingToWS = workingSet.Name;
                                }
                            });
                            if (foundItem === undefined && item.ErrorAddingToWS === '') {
                                item.WorkingSets.push(workingSet.Name);
                            }
                        }
                        item.ShowWorkingSets = system.utilities.isNotUndefinedOrNullOrEmpty(item.WorkingSets) && item.WorkingSets.length > 0 ||
                            item.ErrorAddingToWS !== '';
                        self.refreshWorkingSets(response.WorkingSetList);
                    });
                });
            },
            addCasesToWorkingSet: function (scope, workingSet) {
                var self = this;
                var data = {
                    CaseIds: []
                };
                var list = scope.list;

                list.filter(function (item) {
                    if (item.Selected) {
                        data.CaseIds.push(item.Id);
                    }
                });

                data.WorkingSetId = workingSet.Id;
                self.addToWorkingSet(scope, data);
            },
            removeCasesFromWorkingSet: function (scope, id, removeUrl, editUrl, title) {
                var data = {
                    Id: id,
                    ItemIds: []
                };
                scope.item.Cases.filter(function (item) {
                    if (item.Selected) {
                        data.ItemIds.push(item.Id);
                    }
                });
                ajax.post(removeUrl, data)
                    .success(function (response) {
                        editService.getItem(scope, editUrl, title, function() {
                            flash.onEvent(response);
                            scope.itemId = id;
                            scope.itemIds = system.sortable.getItemIds(response.Cases);
                        });
                    });
            },
            removeFromMyWorkingSets: function (scope) {
                var self = this;
                var data = {
                    Id: scope.item.WorkingSet.Id
                };
                queryService.post2(scope, '/WorkingSets/Remove', data, function (alert) {
                    queryService.get(scope, '/WorkingSets/List').then(function (response) {
                        self.refreshWorkingSets(response);
                        flash.onRedirect(alert);
                        navigate.to('/workingSets/');
                    });
                });
            },
            addNewWorkingSet: function (scope, data) {
                var self = this;
                queryService.postWithValidation(scope, '/WorkingSets/AddNewWorkingSet', data, function (response) {
                    flash.onRedirect(response.Alert);
                    if (flash.isSuccess(response.Alert)) {
                        scope.hideAddWorkingSet = true;
                        self.refreshWorkingSets(response);
                        system.utilities.closeModal("addWorkingSetModal");
                    }
                });
            },
            showWorkingSetInfo: function (scope) {
                var data = {
                    CaseIds: []
                };
                var list = scope.list;

                list.filter(function (item) {
                    data.CaseIds.push(item.Id);
                });

                queryService.post(scope, '/WorkingSets/ShowWorkingSetInfo', data).then(function (response) {
                    angular.forEach(list, function (item) {
                        var result = underscore.find(response.CaseWorkingSets, function (listItem) {
                            return listItem.CaseId === item.Id;
                        });
                        if (system.utilities.isNotUndefinedOrNullOrEmpty(result)) {
                            item.WorkingSets = result.WorkingSets;
                        }
                        item.ShowWorkingSets = system.utilities.isNotUndefinedOrNullOrEmpty(item.WorkingSets) && item.WorkingSets.length > 0;
                    });
                });
            },
            refreshWorkingSets: function (workingSetList) {
                var workingSets = workingSetList.Items;
                $rootScope.WorkingSet = {
                    HasWorkingSets: !system.utilities.isUndefinedOrNull(workingSets) && workingSets.length > 0,
                    AllWorkingSets: workingSets,
                    Count: workingSetList.TotalCount,
                    DefaultWorkingSetSelection: workingSetList.DefaultWorkingSet,
                    AddWorkingSet: workingSetList.AddWorkingSet,
                    WorkingSets: underscore.filter(workingSets, function (workingSet) {
                        return workingSet.Current === false;
                    }),
                    DefaultWorkingSet: underscore.find(workingSets, function (workingSet) {
                        return workingSet.Current === true;
                    })
                };
                $rootScope.WorkingSet.HasOtherWorkingSets = $rootScope.WorkingSet.WorkingSets.length > 0;
            },
            getWorkingSetUrl: function(workingSet) {
                if (workingSet.WorkingSetType === 'Setting') {
                    return "/#/setting/"+ workingSet.ReferenceId +"/edit";
                }
                if (workingSet.WorkingSetType === 'Sale') {
                    return "/#/sale/"+ workingSet.ReferenceId +"/edit";
                }
                return "/#/workingSet/"+ workingSet.Id +"/edit/";
            },
            updateCourtsForCounty: function(scope, countyId, courtType, onSuccess) {
                if (courtType === undefined) {
                    onSuccess({
                        Values: []
                    });
                    return;
                }
                var data = {
                    SelectedCountyId: countyId,
                    SelectedCourtType: courtType.Key
                };
                queryService.post(scope, '/WorkingSets/GetCourtsForCounty', data).then(function (response) {
                    onSuccess(response.CourtNumber);
                });
            }
        };
    }]);
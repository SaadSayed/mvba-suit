import { Button, Card, Spinner, Subtitle2 } from '@fluentui/react-components';
import { cardPanelStyles } from '../../../components/CasePanel/CardPanel';
import { useStore } from '../../../app/stores/store';
import { EffectivePermissionTypes } from '../../../app/stores/userStore/interfaces';
import { observer } from 'mobx-react-lite';
import PermissionButton, { permissionButtonStyles } from './PermissionButton';
import PermissionText from './PermissionText';
import DoubleColumn from '../../../components/layout/DoubleColumn';

const Permissions = () => {
    const { userStore, layoutStore } = useStore();
    const {
        effectivePermissions,
        actualPermissions,
        resetUserPermissions,
        removeUserPermissions,
        changeUserPermissions,
        permissionsLoading
    } = userStore;
    const styles = cardPanelStyles();
    const buttonStyles = permissionButtonStyles();
    const PADDING = 16;
    const width = layoutStore.fullCarddWidth;
    return (
        <>
            <Card className={styles.card} style={{ width }}>
                {permissionsLoading ? (
                    <Spinner />
                ) : (
                    <DoubleColumn
                        left={
                            <>
                                <Subtitle2>My Permissions</Subtitle2>
                                <br />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canChangeBankruptcies
                                    }
                                    permissionText="Can Change Bankruptcies"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canChangeFilingStatus
                                    }
                                    permissionText="Can Change Filing Status"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canChangeLookupData
                                    }
                                    permissionText="Can Change Lookup Data"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canChangeBankruptcyLookupData
                                    }
                                    permissionText="Can Change Bankruptcy Lookup Data"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canChangeOthersComments
                                    }
                                    permissionText="Can Change Others' Comments"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canDeactivateCase
                                    }
                                    permissionText="Can Deactivate Cases"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canDeleteUploadedFiles
                                    }
                                    permissionText="Can Delete Uploaded Files"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canEditAccountTaxes
                                    }
                                    permissionText="Can Edit Account Taxes"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canImportHolds
                                    }
                                    permissionText="Can Import Holds"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canManageDataloads
                                    }
                                    permissionText="Can Manage Dataloads"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canRequestMassMail
                                    }
                                    permissionText="Can Request MassMail"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions?.canSaveTeaData
                                    }
                                    permissionText="Can Save TEA Data"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions.canSeeOthersEFilingsInTheMasterList
                                    }
                                    permissionText="Can See Others' eFilings In The Master List"
                                />
                                <PermissionText
                                    actualPermission={
                                        actualPermissions.canSendLastAction
                                    }
                                    permissionText="Can Send Last Actions"
                                />
                                <br />
                            </>
                        }
                        right={
                            <>
                                {actualPermissions?.canImpersonatePermissions && (
                                    <>
                                        <Subtitle2>Mock Permissions</Subtitle2>
                                        <br />
                                        <div className={buttonStyles.wrapper}>
                                            <Button
                                                id="resetPermissions"
                                                onClick={resetUserPermissions}
                                            >
                                                Reset Permissions
                                            </Button>
                                            <Button
                                                id="removePermissions"
                                                onClick={removeUserPermissions}
                                            >
                                                Remove All Permissions
                                            </Button>
                                        </div>
                                        <br />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canChangeBankruptcies
                                            }
                                            actualPermission={
                                                actualPermissions.canChangeBankruptcies
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToChangeBankruptcies
                                            }
                                            text="To Change Bankruptcies"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canChangeFilingStatus
                                            }
                                            actualPermission={
                                                actualPermissions.canChangeFilingStatus
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToChangeFilingStatus
                                            }
                                            text="To Change Filing Status"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canChangeLookupData
                                            }
                                            actualPermission={
                                                actualPermissions.canChangeLookupData
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToChangeLookupData
                                            }
                                            text="To Change Lookup Data"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canChangeBankruptcyLookupData
                                            }
                                            actualPermission={
                                                actualPermissions.canChangeBankruptcyLookupData
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToChangeBankruptcyLookupData
                                            }
                                            text="To Change Bankruptcy Lookup Data"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canChangeOthersComments
                                            }
                                            actualPermission={
                                                actualPermissions.canChangeOthersComments
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToChangeOthersComments
                                            }
                                            text="To Change Others' Comments"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canDeactivateCase
                                            }
                                            actualPermission={
                                                actualPermissions.canDeactivateCase
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToDeactivateCase
                                            }
                                            text="To Deactivate Cases"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canDeleteUploadedFiles
                                            }
                                            actualPermission={
                                                actualPermissions.canDeleteUploadedFiles
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToDeleteUploadedFiles
                                            }
                                            text="To Delete Uploaded Files"
                                        />

                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canEditAccountTaxes
                                            }
                                            actualPermission={
                                                actualPermissions.canEditAccountTaxes
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToEditAccountTaxes
                                            }
                                            text="To Edit Account Taxes"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canImportHolds
                                            }
                                            actualPermission={
                                                actualPermissions.canImportHolds
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToImportHolds
                                            }
                                            text="To Import Holds"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canManageDataloads
                                            }
                                            actualPermission={
                                                actualPermissions.canManageDataloads
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToManageDataloads
                                            }
                                            text="To Manage Dataloads"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canRequestMassMail
                                            }
                                            actualPermission={
                                                actualPermissions.canRequestMassMail
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToRequestMassMail
                                            }
                                            text="To Request MassMail"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canSaveTeaData
                                            }
                                            actualPermission={
                                                actualPermissions.canSaveTeaData
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToSaveTeaData
                                            }
                                            text="To Save TEA Data"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canSeeOthersEFilingsInTheMasterList
                                            }
                                            actualPermission={
                                                actualPermissions.canSeeOthersEFilingsInTheMasterList
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToSeeOthersEFilingsInTheMasterList
                                            }
                                            text="To See Others' eFilings In The Master List"
                                        />
                                        <PermissionButton
                                            effectivePermission={
                                                effectivePermissions.canSendLastAction
                                            }
                                            actualPermission={
                                                actualPermissions.canSendLastAction
                                            }
                                            permissionType={
                                                EffectivePermissionTypes.ToSendLastAction
                                            }
                                            text="To Send Last Actions"
                                        />
                                    </>
                                )}
                            </>
                        }
                    />
                )}
            </Card>
        </>
    );
};
export default observer(Permissions);

import React from 'react';
import { adminEFilingSettingsPermissions } from '../permissions';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import { MenuItemLink } from '@fluentui/react-components';

/**
 * EFillingSettings Button
 * @returns JSX.Element
 */
const EFillingSettings: React.FC = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    // This permsission has a bug. A user with only a ToChangeFilingStatus
    // will not be able to view this button unless they also have at least one `adminPermission`
    if (adminEFilingSettingsPermissions(effectiveUserPermissions)) {
        return (
            <>
                <MenuItemLink
                    id="lnkEFileTexasSettings"
                    href="/#/eFileTexasSettings/"
                >
                    eFiling Settings
                </MenuItemLink>
            </>
        );
    }
    return <></>;
};
export default observer(EFillingSettings);

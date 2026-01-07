import React from 'react';
import { adminDashboardPermissions } from '../permissions';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import { MenuItemLink } from '@fluentui/react-components';

/**
 * Attorneys
 * @returns JSX.Element
 */
const Dashboard: React.FC = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    if (adminDashboardPermissions(effectiveUserPermissions)) {
        return (
            <>
                <MenuItemLink id="lnkDashBoard" href="/#/dashBoard/">
                    Dashboard
                </MenuItemLink>
            </>
        );
    }
    return <></>;
};
export default observer(Dashboard);

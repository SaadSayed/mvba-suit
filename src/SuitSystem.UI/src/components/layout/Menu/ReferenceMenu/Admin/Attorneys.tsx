import React from 'react';
import { adminAttorneyPermissions } from '../permissions';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import { MenuItemLink } from '@fluentui/react-components';
/**
 * Attorneys
 * @returns JSX.Element
 */
const Attorneys: React.FC = () => {
    const { effectiveUserPermissions } = useStore().userStore;

    if (adminAttorneyPermissions(effectiveUserPermissions)) {
        return (
            <>
                <MenuItemLink id="lnkAdminAttorneyList" href="/#/attorneys/">
                    Attorneys
                </MenuItemLink>
            </>
        );
    }
    return <></>;
};
export default observer(Attorneys);

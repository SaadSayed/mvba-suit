import React from 'react';
import { adminEntitiesPermissions } from '../permissions';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import { MenuItemLink } from '@fluentui/react-components';

/**
 * Entities Button
 * @returns JSX.Element
 */
const Entities: React.FC = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    if (adminEntitiesPermissions(effectiveUserPermissions)) {
        return (
            <>
                <MenuItemLink id="lnkEntityList" href="/#/entities/">
                    Entities
                </MenuItemLink>
            </>
        );
    }
    return <></>;
};
export default observer(Entities);

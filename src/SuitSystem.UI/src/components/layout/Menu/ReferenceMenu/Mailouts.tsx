import React from 'react';
import { mailoutsPermissions } from './permissions';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import { Menu, MenuItem, MenuList, MenuPopover, MenuTrigger } from '@fluentui/react-components';
import { RoutePath } from '../../../../pages/Mailouts/routes';
import NaveItemRoute from '../../SideNav/Menu/NavItemRoute';

/**
 * Mailouts
 * @returns  Mailouts sub menu list
 */
const Mailouts: React.FC = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    if (mailoutsPermissions(effectiveUserPermissions)) {
        return (
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <MenuItem>Mailouts</MenuItem>
                </MenuTrigger>
                <MenuPopover>
                    <MenuList>
                        <NaveItemRoute
                            id="lnkMassMailDefaults"
                            to={RoutePath.JurisdictionDefaults}
                        >
                            Jurisdiction Defaults
                        </NaveItemRoute>
                        <NaveItemRoute
                            id="lnkLetterTemplates"
                            to={RoutePath.LetterTemplates}
                        >
                            Letter Templates
                        </NaveItemRoute>
                        <NaveItemRoute
                            id="lnkWorkOrders"
                            to={RoutePath.WorkOrders}
                        >
                            Mailout Work Orders
                        </NaveItemRoute>
                    </MenuList>
                </MenuPopover>
            </Menu>
        );
    }
    return <></>;
};
export default observer(Mailouts);

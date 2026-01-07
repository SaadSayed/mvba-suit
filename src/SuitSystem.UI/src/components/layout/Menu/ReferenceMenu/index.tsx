import React from 'react';
import { referenceMenuPermissions } from './permissions';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';

// child components
import Mailouts from './Mailouts';
import Suit from './Suit';
import Bankruptcy from './Bankruptcy';
import Admin from './Admin';
import PermissionFreeMenu from './PermissionFreeMenu';
import { Menu, MenuButton, MenuList, MenuPopover, MenuTrigger, makeStyles } from '@fluentui/react-components';

const useStyles = makeStyles({
    menu: {},
    table: {
        minWidth: '600px'
    }
});

const ReferenceMenu: React.FC = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;
    const styles = useStyles();
    return (
        <Menu>
            <MenuTrigger disableButtonEnhancement>
                <MenuButton id="lnkReference" appearance="subtle">
                    Reference
                </MenuButton>
            </MenuTrigger>
            <MenuPopover className={styles.menu}>
                {(() => {
                    if (referenceMenuPermissions(effectiveUserPermissions)) {
                        return (
                            <MenuList>
                                <Mailouts />
                                <Suit />
                                <Bankruptcy />
                                <Admin />
                            </MenuList>
                        );
                    } else {
                        return <PermissionFreeMenu />;
                    }
                })()}
            </MenuPopover>
        </Menu>
    );
};
export default observer(ReferenceMenu);

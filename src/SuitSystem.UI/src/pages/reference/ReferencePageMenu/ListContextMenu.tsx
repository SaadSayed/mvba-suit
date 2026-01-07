import { MoreHorizontalRegular } from '@fluentui/react-icons';
import {  Menu, MenuTrigger, MenuList, MenuPopover, Button, TableCellActions, makeStyles } from '@fluentui/react-components';
import React from 'react';
import { EditIcon, ViewIcon } from '../../../components/icons';
import NaveItemRoute from '../../../components/layout/SideNav/Menu/NavItemRoute';


const useStyles = makeStyles({
    popover: {
        zIndex: 1000
    }
});

const ListContextMenu = ({
    viewRoute, 
    editRoute,
    menu=<></>
}: {
    viewRoute: string;
    editRoute: string;
    menu?: React.ReactNode;
}) => 
 {
    const styles = useStyles();
    return (
        <>
            <TableCellActions>
                <Menu hasIcons>
                    <MenuTrigger>
                        <Button
                            appearance="subtle"
                            aria-label="more"
                            icon={<MoreHorizontalRegular />}
                        />
                    </MenuTrigger>

                    <MenuPopover
                        className={styles.popover}
                    >
                        <MenuList>
                            <NaveItemRoute to={viewRoute} icon={<ViewIcon />}>
                                View
                            </NaveItemRoute>
                            <NaveItemRoute to={editRoute} icon={<EditIcon />}>
                                Edit
                            </NaveItemRoute>
                            {menu}
                        </MenuList>
                    </MenuPopover>
                </Menu>
            </TableCellActions>
        </>
    );
};
export default ListContextMenu;

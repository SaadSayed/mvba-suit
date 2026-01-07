import {
    Button,
    Menu,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger
} from '@fluentui/react-components';
import { IWorkOrderFile } from '../../../../../app/interfaces/IFile';
import { MoreHorizontalRegular } from '@fluentui/react-icons';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import NavItemRoute from '../../../../../components/layout/SideNav/Menu/NavItemRoute';

const ActionMenu = ({ workOrderId, fileId }: { workOrderId: string; fileId: string }) => {
    const { fileStore } = useMailoutStore();
    return (
        <>
            <Menu hasIcons>
                <MenuTrigger>
                    <Button
                        appearance="subtle"
                        aria-label="more"
                        icon={<MoreHorizontalRegular />}
                    />
                </MenuTrigger>

                <MenuPopover>
                    <MenuList>
                        <NavItemRoute
                          to={`/mailouts/work-orders/${workOrderId}/files/${fileId}`}
                        >
                            Edit
                        </NavItemRoute>
                        <MenuItem
                            onClick={() => fileStore.downloadFile(fileId)}
                        >
                            Download
                        </MenuItem>
                        <MenuItem
                            onClick={() => fileStore.deleteFile({ids: [fileId]})}
                        >
                            Delete
                        </MenuItem>
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default ActionMenu;

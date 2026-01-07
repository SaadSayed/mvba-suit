import {
    Button,
    Menu,
    MenuTrigger,
    MenuList,
    MenuPopover
} from '@fluentui/react-components';
import { AddCircleIcon } from '../../../components/icons';
import { ClerkRoutePath } from '../Clerks/routes';
import { CoPlaintiffRoutePath } from '../CoPlaintiffs/routes';
import {
    NewspaperRoutePath
} from '../Newspapers/routes';
import NaveItemRoute from '../../../components/layout/SideNav/Menu/NavItemRoute';
import { useStore } from '../../../app/stores/store';
import { userHasReferencePageEditPermission } from '../userPermissions';

export const CreateNewButton = () => {
    const { userStore } = useStore();
    const permission = userHasReferencePageEditPermission(userStore.effectivePermissions);
    if (!permission) {
        return <></>;
    }
    return (
        <Menu>
            <MenuTrigger disableButtonEnhancement>
                <Button icon={<AddCircleIcon />}>Create New</Button>
            </MenuTrigger>

            <MenuPopover>
                <MenuList>
                    <NaveItemRoute to={ClerkRoutePath.NewClerk}>
                        Clerk{' '}
                    </NaveItemRoute>
                    <NaveItemRoute to={CoPlaintiffRoutePath.NewCoPlaintiff}>
                        Co-Plaintiff
                    </NaveItemRoute>
                    <NaveItemRoute to={NewspaperRoutePath.NewNewspaper}>
                        Newspaper
                    </NaveItemRoute>
                </MenuList>
            </MenuPopover>
        </Menu>
    );
};

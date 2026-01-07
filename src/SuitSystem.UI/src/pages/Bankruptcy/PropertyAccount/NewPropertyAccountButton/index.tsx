import {
    Badge,
    Menu,
    MenuButton,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger,
    Tooltip
} from '@fluentui/react-components';

import { observer } from 'mobx-react-lite';
import {
    AddIcon,
    SearchIcon,
    TaskListSquareAddIcon
} from '../../../../components/icons';
import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import MenuLink from '../../../../components/layout/SideNav/Menu/MenuLink';
/**
 *  NewPropertyAccountButton is very similar to NewTractsButton
 *  The UX for these two buttons should be consistent.
 *  If you make changes to one, consider making similar changes to the other.
 * @returns
 */
const NewPropertyAccountButton = () => {
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const { tractStore } = useBankruptcyCaseStore();
    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <Tooltip
                        content="Create New Property Account"
                        relationship="label"
                    >
                        <MenuButton icon={<AddIcon />} appearance="subtle" />
                    </Tooltip>
                </MenuTrigger>
                <MenuPopover>
                    <MenuList>
                        <MenuLink to={`/bankruptcy/${id}/tracts/${id2}/property-accounts/new`} icon={<AddIcon />}>
                            Enter New Property Account
                        </MenuLink>
                        <MenuLink
                            to={`/bankruptcy/${id}/tracts/${id2}/property-accounts/search-property-accounts`}
                            icon={<SearchIcon />}
                        >
                            Search Property Accounts
                        </MenuLink>

                        <MenuLink
                            to={`/bankruptcy/${id}/tracts/${id2}/property-accounts/batch-account-list`}
                            icon={<TaskListSquareAddIcon />}
                            disabled={
                                tractStore.batchAccountsNotOnBankruptcy
                                    .length === 0
                            }
                        >
                            {tractStore.batchAccountsNotOnBankruptcy.length >
                            0 ? (
                                <>
                                    Create Account from Batch{' '}
                                    <Badge>
                                        {
                                            tractStore
                                                .batchAccountsNotOnBankruptcy
                                                .length
                                        }
                                    </Badge>
                                </>
                            ) : (
                                <>No Batch Accounts Available</>
                            )}
                        </MenuLink>
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default observer(NewPropertyAccountButton);

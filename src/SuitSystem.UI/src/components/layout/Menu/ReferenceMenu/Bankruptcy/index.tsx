import React from 'react';
import { bankruptcyPermissions } from '../permissions';
import BankruptcyChangeData from './BankruptcyChangeData';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import {
    Menu,
    MenuItem,
    MenuList,
    MenuPopover,
    MenuTrigger
} from '@fluentui/react-components';
import NavItemRoute from '../../../SideNav/Menu/NavItemRoute';
import { CommonBankruptcyAttorneyPath } from '../../../../../pages/reference/CommonBankruptcyAttorneys/routes';
import { CommonBankruptcyTrusteePath } from '../../../../../pages/reference/CommonBankruptcyTrustees/routes';
import { ClaimAgentsPath } from '../../../../../pages/reference/claimsAgents/routes';

/**
 * Bankruptcy
 * @returns Bankruptcy sub menu list.
 */
const Bankruptcy: React.FC = () => {
    return (
        <>
            <Menu>
                <MenuTrigger disableButtonEnhancement>
                    <MenuItem>Bankruptcy</MenuItem>
                </MenuTrigger>
                <MenuPopover>
                    <MenuList>
                        <NavItemRoute
                            id="lnkClaimAgentsList"
                            to={ClaimAgentsPath.List}
                        >
                            Claims Agents
                        </NavItemRoute>
                        <NavItemRoute
                            id="lnkAdminCommonBankruptcyAttorneyList"
                            to={CommonBankruptcyAttorneyPath.List}
                        >
                            Common Attorneys
                        </NavItemRoute>
                        <NavItemRoute
                            id="lnkAdminCommonBankruptcyTrusteeList"
                            to={CommonBankruptcyTrusteePath.List}
                        >
                            Common Trustees
                        </NavItemRoute>
                        <BankruptcyChangeData />
                    </MenuList>
                </MenuPopover>
            </Menu>
        </>
    );
};
export default observer(Bankruptcy);

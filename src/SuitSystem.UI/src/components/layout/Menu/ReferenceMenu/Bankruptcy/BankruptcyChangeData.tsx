import { MenuItemLink } from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import React from 'react';
import { useStore } from '../../../../../app/stores/store';
import { bankruptcyChangeDataPermissions } from '../permissions';
import NavItemRoute from '../../../SideNav/Menu/NavItemRoute';
import { BankruptcyCourtPath } from '../../../../../pages/reference/BankruptcyCourt/routes';
import { PacerNamePath } from '../../../../../pages/reference/PacerNames/routes';

const BankruptcyChangeData: React.FC = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;
    if (bankruptcyChangeDataPermissions(effectiveUserPermissions)) {
        return (
            <>
                <NavItemRoute
                    id="lnkAdminBankruptcyCourtList"
                    to={BankruptcyCourtPath.List}
                >
                    Courts
                </NavItemRoute>
                <NavItemRoute
                    id="lnkAdminBankruptcyPacerNameCorrectionList"
                    to={PacerNamePath.List}
                >
                    PACER Name Corrections
                </NavItemRoute>
            </>
        );
    }
    return <></>;
};
export default observer(BankruptcyChangeData);

import React from 'react';
import { adminEntitiesPermissions } from '../permissions';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../../app/stores/store';
import { MenuItemLink } from '@fluentui/react-components';

/**
 * MoreAdminButtons Button
 * @returns JSX.Element
 */
const MoreAdminButtons: React.FC = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    if (adminEntitiesPermissions(effectiveUserPermissions)) {
        return (
            <>
                <MenuItemLink
                    id="lnkLegalDocumentList"
                    href="/#/legalDocuments/"
                >
                    Legal Documents
                </MenuItemLink>
                <MenuItemLink id="lnkOfficeList" href="/#/offices/">
                    Offices
                </MenuItemLink>
                <MenuItemLink
                    id="lnkPenaltyAndInterestRateList"
                    href="/#/penaltyAndInterestRates/"
                >
                    Penalty and Interest Rates
                </MenuItemLink>
                <MenuItemLink id="lnkAdminUserList" href="/#/users/">
                    Users
                </MenuItemLink>
            </>
        );
    }
    return <></>;
};
export default observer(MoreAdminButtons);

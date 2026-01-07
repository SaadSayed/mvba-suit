import { Menu, MenuItem, MenuItemLink, MenuList, MenuPopover, MenuTrigger } from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';
import React from 'react';
import { useStore } from '../../../../app/stores/store';
import { ClerkRoutePath } from '../../../../pages/reference/Clerks/routes';
import { CoPlaintiffRoutePath } from '../../../../pages/reference/CoPlaintiffs/routes';
import { NewspaperRoutePath } from '../../../../pages/reference/Newspapers/routes';
import NaveItemRoute from '../../SideNav/Menu/NavItemRoute';

/**
 * Suit
 * TODO: Refactor this list to use permission utility helpers.
 * @returns Suit sub menu list.
 */
const Suit: React.FC = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    return (
        <Menu>
            <MenuTrigger disableButtonEnhancement>
                <MenuItem>Suit</MenuItem>
            </MenuTrigger>
            <MenuPopover>
                <MenuList>
                    <MenuItemLink
                        id="lnkSuitProcessingInstructionsList"
                        href="/#/suitProcessingInstructions/"
                    >
                        Suit Processing Instructions
                    </MenuItemLink>
                    <NaveItemRoute
                        id="lnkAdminClerkList"
                        to={ClerkRoutePath.Clerks}
                    >
                        Clerks
                    </NaveItemRoute>
                    <MenuItemLink
                        id="lnkAdminCommonDefendantList"
                        href="/#/commonDefendants/"
                    >
                        Common Defendants
                    </MenuItemLink>
                    {effectiveUserPermissions.canChangeLookupData && (
                        <MenuItemLink
                            id="lnkAdminCommonServicePartyList"
                            href="/#/commonServiceParties/"
                        >
                            Common Service Parties
                        </MenuItemLink>
                    )}
                    {effectiveUserPermissions.canChangeLookupData && (
                        <NaveItemRoute
                            id="lnkAdminCoPlaintiffList"
                            to={CoPlaintiffRoutePath.ListCoPlaintiffs}
                        >
                            Co-Plaintiffs
                        </NaveItemRoute>
                    )}
                    {effectiveUserPermissions.canChangeLookupData && (
                        <MenuItemLink
                            id="lnkAdminCoPlaintiffTypeList"
                            href="/#/coPlaintiffTypes/"
                        >
                            Co-Plaintiff Types
                        </MenuItemLink>
                    )}
                    <MenuItemLink id="lnkAdminCountyList" href="/#/counties/">
                        Counties
                    </MenuItemLink>
                    <MenuItemLink id="lnkFormsBank" href="/#/formsBank/">
                        Forms Bank
                    </MenuItemLink>
                    <MenuItemLink
                        id="lnkAdminJurisdictionList"
                        href="/#/jurisdictions/"
                    >
                        Jurisdictions
                    </MenuItemLink>
                    <MenuItemLink
                        id="lnkAdminLawOfficerList"
                        href="/#/lawOfficers/"
                    >
                        Law Officers
                    </MenuItemLink>
                    <NaveItemRoute
                        id="lnkAdminNewspaperList"
                        to={NewspaperRoutePath.ListNewspapers}
                    >
                        Newspapers
                    </NaveItemRoute>
                    <MenuItemLink
                        id="lnkAdminStateCourtList"
                        href="/#/stateCourts/"
                    >
                        State Courts
                    </MenuItemLink>
                    {effectiveUserPermissions.canChangeLookupData && (
                        <MenuItemLink
                            id="lnkAdminUSAttorneyList"
                            href="/#/usAttorneys/"
                        >
                            U.S. Attorneys
                        </MenuItemLink>
                    )}
                </MenuList>
            </MenuPopover>
        </Menu>
    );
};
export default observer(Suit);

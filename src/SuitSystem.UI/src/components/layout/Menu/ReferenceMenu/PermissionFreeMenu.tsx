import { MenuItemLink } from '@fluentui/react-components';
import React from 'react';

/**
 * PermissionFreeMenu for users who do not have any permissions.
 * @returns MenuList of permission free links.
 */
const PermissionFreeMenu: React.FC = () => {
    return (
        <>
            <MenuItemLink id="lnkAdminClerkList" href="/UI/clerks">
                Clerks
            </MenuItemLink>
            <MenuItemLink
                id="lnkAdminCommonDefendantList"
                href="/#/commonDefendants"
            >
                Common Defendants
            </MenuItemLink>
            <MenuItemLink id="lnkAdminCountyList" href="/#/counties">
                Counties
            </MenuItemLink>
            <MenuItemLink id="lnkFormsBank" href="/#/formsBank">
                Forms Bank
            </MenuItemLink>
            <MenuItemLink id="lnkAdminJurisdictionList" href="/#/jurisdictions">
                Jurisidctions
            </MenuItemLink>
            <MenuItemLink id="lnkAdminLawOfficerList" href="/#/lawOfficers">
                Law Officers
            </MenuItemLink>
            <MenuItemLink id="lnkAdminNewspaperList" href="/UI/newspapers">
                Newpapers
            </MenuItemLink>
            <MenuItemLink id="lnkAdminStateCourtList" href="/#/stateCourts">
                State Courts
            </MenuItemLink>
            <MenuItemLink
                id="lnkSuitProcessingInstructionsList"
                href="/#/suitProcessingInstructions/"
            >
                Suit Processing Instructions
            </MenuItemLink>
            <div className="divider" />
            <MenuItemLink
                target="_ReleaseNotes"
                href="/ReleaseNotes/index.html"
            >
                Release Notes
            </MenuItemLink>
        </>
    );
};
export default PermissionFreeMenu;

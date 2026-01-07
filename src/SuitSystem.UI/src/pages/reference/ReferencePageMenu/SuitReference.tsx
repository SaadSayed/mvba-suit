import NavItemRoute from '../../../components/layout/SideNav/Menu/NavItemRoute';
import { ClerkRoutePath } from '../Clerks/routes';
import { CoPlaintiffRoutePath } from '../CoPlaintiffs/routes';
import { NewspaperRoutePath } from '../Newspapers/routes';
import { useStore } from '../../../app/stores/store';
import { userHasReferencePageEditPermission } from '../userPermissions';
import NavItemLink from '../../../components/layout/SideNav/Menu/NavItemLink';

export const SUIT_REFERENCE_TITLE = 'Suit Reference';

const SuitReference = () => {
    const { userStore } = useStore();
    const permissions = userHasReferencePageEditPermission(
        userStore.effectivePermissions
    );
    return (
        <>
            <NavItemLink href="/#/suitProcessingInstructions/">
                Suit Processing Instructions
            </NavItemLink>
            <NavItemLink href="/#/commonDefendants/">
                Common Defendants
            </NavItemLink>
            {permissions && (
                <NavItemLink href="/#/commonServiceParties/">
                    Common Service Parties
                </NavItemLink>
            )}
            <NavItemRoute to={ClerkRoutePath.Clerks} resetTitle>
                Clerks
            </NavItemRoute>
            {permissions && (
                <NavItemRoute
                    to={CoPlaintiffRoutePath.ListCoPlaintiffs}
                    resetTitle
                >
                    Co-Plaintiffs
                </NavItemRoute>
            )}
            {permissions && (
                <NavItemLink href="/#/coPlaintiffTypes/">
                    Co-Plaintiff Types
                </NavItemLink>
            )}
            <NavItemLink href="/#/counties/">Counties</NavItemLink>
            <NavItemLink href="/#/formsBank/">Forms Bank</NavItemLink>
            <NavItemLink href="/#/jurisdictions/">Jurisdictions</NavItemLink>
            <NavItemLink href="/#/lawOfficers/">Law Officers</NavItemLink>

            <NavItemRoute to={NewspaperRoutePath.ListNewspapers} resetTitle>
                Newspapers
            </NavItemRoute>
            <NavItemLink href="/#/stateCourts/">State Courts</NavItemLink>
            {permissions && (
                <NavItemLink href="/#/usAttorneys/">U.S. Attorneys</NavItemLink>
            )}
        </>
    );
};
export default SuitReference;

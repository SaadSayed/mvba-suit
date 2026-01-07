
import NavItemRoute from '../../../components/layout/SideNav/Menu/NavItemRoute';
import { CommonBankruptcyAttorneyPath } from '../CommonBankruptcyAttorneys/routes';
import { CommonBankruptcyTrusteePath } from '../CommonBankruptcyTrustees/routes';
import { BankruptcyCourtPath } from '../BankruptcyCourt/routes';
import { PacerNamePath } from '../PacerNames/routes';
import { useStore } from '../../../app/stores/store';
import { bankruptcyChangeDataPermissions } from '../../../components/layout/Menu/ReferenceMenu/permissions';
import { ClaimAgentsPath } from '../claimsAgents/routes';

const BankruptcyReference = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;
    const BKReferencePermissions = bankruptcyChangeDataPermissions(
        effectiveUserPermissions
    );
    return (
        <>
            {BKReferencePermissions && (
                <NavItemRoute
                    to={BankruptcyCourtPath.List}
                    resetTitle
                >
                    Bankruptcy Courts
                </NavItemRoute>
            )}
            <NavItemRoute to={ClaimAgentsPath.List} >
                Claims Agents
            </NavItemRoute>
            <NavItemRoute
                to={CommonBankruptcyAttorneyPath.List}
                resetTitle
            >
                Common Attorneys
            </NavItemRoute>
            <NavItemRoute
                to={CommonBankruptcyTrusteePath.List}
                resetTitle
            >
                Common Trustees
            </NavItemRoute>
            {BKReferencePermissions && (
                <>
                    <NavItemRoute
                        to={PacerNamePath.List}
                        resetTitle
                    >
                        PACER Name Corrections
                    </NavItemRoute>
                </>
            )}
        </>
    );
};
export default BankruptcyReference;
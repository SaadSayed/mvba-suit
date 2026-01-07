import { useStore } from '../../../../app/stores/store';
import { bankruptcyChangeDataPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import PageItemRoute from '../../../../components/layout/SideNav/Menu/PageItemRoute';
import ViewCard from '../../../../components/ViewCard';
import { BankruptcyCourtPath } from '../../BankruptcyCourt/routes';
import { ClaimAgentsPath } from '../../claimsAgents/routes';
import { CommonBankruptcyAttorneyPath } from '../../CommonBankruptcyAttorneys/routes';
import { CommonBankruptcyTrusteePath } from '../../CommonBankruptcyTrustees/routes';
import { PacerNamePath } from '../../PacerNames/routes';

const BankruptcyReference = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;
    const BKReferencePermissions = bankruptcyChangeDataPermissions(
        effectiveUserPermissions
    );

    return (
        <>
            <ViewCard
                title="Bankruptcy Reference"
                description=""
                style={{
                    maxWidth: 'calc(100vw - 100px',
                    maxHeight: '400px'
                }}
            >
                {BKReferencePermissions && (
                    <PageItemRoute to={BankruptcyCourtPath.List}>
                        Bankruptcy Courts
                    </PageItemRoute>
                )}
                <PageItemRoute to={ClaimAgentsPath.List}>
                    Claim Agents
                </PageItemRoute>
                <PageItemRoute to={CommonBankruptcyAttorneyPath.List}>
                    Common Attorneys
                </PageItemRoute>
                <PageItemRoute to={CommonBankruptcyTrusteePath.List}>
                    Common Trustees
                </PageItemRoute>
                {BKReferencePermissions && (
                    <PageItemRoute to={PacerNamePath.List}>
                        Pacer Names
                    </PageItemRoute>
                )}
            </ViewCard>
        </>
    );
};
export default BankruptcyReference;

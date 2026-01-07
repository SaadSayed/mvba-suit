import { MenuDivider } from '@fluentui/react-components';
import { useStore } from '../../../../app/stores/store';
import { adminAttorneyPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import PageItemLink from '../../../../components/layout/SideNav/Menu/PageItemLink';
import PageItemRoute from '../../../../components/layout/SideNav/Menu/PageItemRoute';
import ViewCard from '../../../../components/ViewCard';

const AdminReference = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;
    const adminPermission = adminAttorneyPermissions(effectiveUserPermissions);
    return (
        <>
            <ViewCard
                title="Admin Reference"
                description=""
                style={{
                    maxWidth: 'calc(100vw - 100px',
                    maxHeight: '400px'
                }}
            >
                {adminPermission && (
                    <>
                        <PageItemLink
                            id="lnkAdminAttorneyList"
                            href="/#/attorneys/"
                        >
                            Attorneys
                        </PageItemLink>
                        <PageItemLink
                            id="lnkEFileTexasSettings"
                            href="/#/eFileTexasSettings/"
                        >
                            eFiling Settings
                        </PageItemLink>
                        <PageItemLink id="lnkEntityList" href="/#/entities/">
                            Entities
                        </PageItemLink>
                        <PageItemLink
                            id="lnkLegalDocumentList"
                            href="/#/legalDocuments/"
                        >
                            Legal Documents
                        </PageItemLink>
                        <PageItemLink id="lnkOfficeList" href="/#/offices/">
                            Offices
                        </PageItemLink>
                        <PageItemLink
                            id="lnkPenaltyAndInterestRateList"
                            href="/#/penaltyAndInterestRates/"
                        >
                            Penalty and Interest Rates
                        </PageItemLink>
                        <PageItemLink id="lnkAdminUserList" href="/#/users/">
                            Users
                        </PageItemLink>
                        <MenuDivider />
                    </>
                )}
                <PageItemLink id="lnkDashBoard" href="/#/dashBoard/">
                    Dashboard
                </PageItemLink>
                <PageItemRoute id="lnkHoldsList" to="/holds">
                    Holds
                </PageItemRoute>
                <PageItemLink href="/ReleaseNotes/index.html">
                    Release Notes
                </PageItemLink>
            </ViewCard>
        </>
    );
};
export default AdminReference;

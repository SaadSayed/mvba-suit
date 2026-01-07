import { useStore } from '../../../../app/stores/store';
import { bankruptcyChangeDataPermissions } from '../../../../components/layout/Menu/ReferenceMenu/permissions';
import PageItemLink from '../../../../components/layout/SideNav/Menu/PageItemLink';
import PageItemRoute from '../../../../components/layout/SideNav/Menu/PageItemRoute';
import ViewCard from '../../../../components/ViewCard';
import { BankruptcyCourtPath } from '../../BankruptcyCourt/routes';
import { ClerkRoutePath } from '../../Clerks/routes';
import { CommonBankruptcyAttorneyPath } from '../../CommonBankruptcyAttorneys/routes';
import { CommonBankruptcyTrusteePath } from '../../CommonBankruptcyTrustees/routes';
import { CoPlaintiffRoutePath } from '../../CoPlaintiffs/routes';
import { NewspaperRoutePath } from '../../Newspapers/routes';
import { PacerNamePath } from '../../PacerNames/routes';

const SuiteReference = () => {
    const { userStore } = useStore();
    const { effectiveUserPermissions } = userStore;

    return (
        <>
                <ViewCard
                    title="Suit Reference"
                    description=""
                    style={{
                        maxWidth: 'calc(100vw - 100px',
                        maxHeight: '400px'
                    }}
                >
                    <PageItemLink
                        id="lnkSuitProcessingInstructionsList"
                        href="/#/suitProcessingInstructions/"
                    >
                        Suit Processing Instructions
                    </PageItemLink>
                    <PageItemRoute
                        id="lnkAdminClerkList"
                        to={ClerkRoutePath.Clerks}
                    >
                        Clerks
                    </PageItemRoute>
                    <PageItemLink
                        id="lnkAdminCommonDefendantList"
                        href="/#/commonDefendants/"
                    >
                        Common Defendants
                    </PageItemLink>
                    {effectiveUserPermissions.canChangeLookupData && (
                        <PageItemLink
                            id="lnkAdminCommonServicePartyList"
                            href="/#/commonServiceParties/"
                        >
                            Common Service Parties
                        </PageItemLink>
                    )}
                    {effectiveUserPermissions.canChangeLookupData && (
                        <PageItemRoute
                            id="lnkAdminCoPlaintiffList"
                            to={CoPlaintiffRoutePath.ListCoPlaintiffs}
                        >
                            Co-Plaintiffs
                        </PageItemRoute>
                    )}
                    {effectiveUserPermissions.canChangeLookupData && (
                        <PageItemLink
                            id="lnkAdminCoPlaintiffTypeList"
                            href="/#/coPlaintiffTypes/"
                        >
                            Co-Plaintiff Types
                        </PageItemLink>
                    )}
                    <PageItemLink id="lnkAdminCountyList" href="/#/counties/">
                        Counties
                    </PageItemLink>
                    <PageItemLink id="lnkFormsBank" href="/#/formsBank/">
                        Forms Bank
                    </PageItemLink>
                    <PageItemLink
                        id="lnkAdminJurisdictionList"
                        href="/#/jurisdictions/"
                    >
                        Jurisdictions
                    </PageItemLink>
                    <PageItemLink
                        id="lnkAdminLawOfficerList"
                        href="/#/lawOfficers/"
                    >
                        Law Officers
                    </PageItemLink>
                    <PageItemRoute
                        id="lnkAdminNewspaperList"
                        to={NewspaperRoutePath.ListNewspapers}
                    >
                        Newspapers
                    </PageItemRoute>
                    <PageItemLink
                        id="lnkAdminStateCourtList"
                        href="/#/stateCourts/"
                    >
                        State Courts
                    </PageItemLink>
                    {effectiveUserPermissions.canChangeLookupData && (
                        <PageItemLink
                            id="lnkAdminUSAttorneyList"
                            href="/#/usAttorneys/"
                        >
                            U.S. Attorneys
                        </PageItemLink>
                    )}
                </ViewCard>
        </>
    );
};
export default SuiteReference;

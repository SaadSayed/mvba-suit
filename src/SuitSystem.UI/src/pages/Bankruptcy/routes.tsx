import { loadable } from '../../app/utilities/loadable';
import ErrorPage from '../error/ErrorPage';

// --- Direct Page Imports ---
import BankruptcyLayout from './Layout';
import BankruptcyCaseLayout from './Case/CaseLayout';
import BankruptcyHomePage from './index';
import BankruptcyCasePage from './Case';
import BankruptcySearchPage from './Search';
import BankruptcyAdvancedSearchPage from './AdvancedSearch';
import { bankruptcyTractRoutes } from './Tract/routes';
import { RouteObject } from 'react-router-dom';
import { userPermissionStorage } from '../../app/stores/storage/storage';
import { bankruptcyPermissions } from '../../components/layout/Menu/ReferenceMenu/permissions';
import { CasePanelLoader, FormPageLoader } from '../../components/Loaders/PageLoader';
import { withRouteGuard } from '../error/RouteGuard';
import { bankruptcyCaseHistoryRoutes } from './CaseHistory/routes';
import { bankruptcyParticipantRoutes } from './Participant/routes';
import { bankruptcyClaimantsRoutes } from './Claimant/routes';
import { bankruptcyAttorneyRoutes } from './Attorney/routes';
import { bankruptcyCaseDetailsRoutes } from './CaseDetails/routes';
import { bankruptcyDebtorOtherBusinessNamesRoutes } from './DebtorOtherBusinessNames/routes';
import { bankruptcyFileRoutes } from './File/routes';
import { linkedSuitsRoutes } from './LinkedSuits/routes';
import { bankruptcySearchPropertyAccountsRoutes } from './SearchPropertyAccounts/routes';
import { staticBankruptcyCourtRoutes } from '../reference/BankruptcyCourt/routes';
import { staticClaimAgentsRoutes } from '../reference/claimsAgents/routes';
import { staticCommonBankruptcyAttorneyRoutes } from '../reference/CommonBankruptcyAttorneys/routes';
import { staticCommonBankruptcyTrusteeRoutes } from '../reference/CommonBankruptcyTrustees/routes';
import { staticPacerNameRoutes } from '../reference/PacerNames/routes';
import { documentGenerationRoutes } from './DocumentGeneration/routes';

// 🧭 Resolve user permissions
const userPermission = userPermissionStorage.get();
const permission = userPermission
    ? bankruptcyPermissions(userPermission)
    : false;

// 🌀 Loadable pages
const LoadableBankruptcyHomePage = loadable(() => import('./index'), {
    fallback: <CasePanelLoader />
});

const LoadableCreateCasePage = loadable(() => import('./CaseDetails/New/index'), {
  fallback: <FormPageLoader />,
});
const BankruptcyCreateCasePage = withRouteGuard(LoadableCreateCasePage, permission);

// 🧱 Guarded routes
const CasePage = withRouteGuard(BankruptcyCasePage, true);

export const bankruptcyRoutes: RouteObject[] = [
    {
        path: 'bankruptcy',
        element: <BankruptcyLayout />,
        errorElement: <ErrorPage />,
        children: [
            // /bankruptcy
            {
                index: true,
                element: <LoadableBankruptcyHomePage />,
                errorElement: <ErrorPage />
            },

            // /bankruptcy/search
            {
                path: 'search',
                element: <BankruptcySearchPage />,
                errorElement: <ErrorPage />
            },

            // /bankruptcy/advanced-search
            {
                path: 'advanced-search',
                element: <BankruptcyAdvancedSearchPage />,
                errorElement: <ErrorPage />
            },
            {
                path: 'new',
                element: <BankruptcyCreateCasePage />,
                errorElement: <ErrorPage />
            },

            // Reference page routes 
            ...staticBankruptcyCourtRoutes,
            ...staticClaimAgentsRoutes,
            ...staticCommonBankruptcyAttorneyRoutes,
            ...staticCommonBankruptcyTrusteeRoutes,
            ...staticPacerNameRoutes,



            // /bankruptcy/:id (Bankruptcy Case)
            {
                path: ':id',
                element: <BankruptcyCaseLayout />,
                errorElement: <ErrorPage />,
                children: [
                    {
                        index: true,
                        element: <CasePage />,
                        errorElement: <ErrorPage />
                    },
                     ...documentGenerationRoutes,
                    ...bankruptcyCaseDetailsRoutes,
                    ...bankruptcyAttorneyRoutes,
                    ...bankruptcyCaseHistoryRoutes,
                    ...bankruptcyClaimantsRoutes,
                    ...bankruptcyParticipantRoutes,
                    ...bankruptcyTractRoutes,
                    ...bankruptcyFileRoutes,
                    ...bankruptcyDebtorOtherBusinessNamesRoutes,
                    ...linkedSuitsRoutes,
                    ...bankruptcySearchPropertyAccountsRoutes
                ]
            }
        ]
    }
];

// --- Enum for consistent linking throughout the app ---
export enum BankruptcyRoutes {
    Home = '/bankruptcy',
    Case = '/bankruptcy/:id',
    Search = '/bankruptcy/search',
    AdvancedSearch = '/bankruptcy/advanced-search'
}

// --- Entity Type Helper ---
export type BankruptcyEntityType =
    | 'bankruptcy'
    | 'tracts'
    | 'participants'
    | 'attorneys'
    | 'case-details'
    | 'history'
    | 'claimants'
    | 'files'
    | 'property-accounts'
    | 'linked-suits';

import { loadable } from '../../../app/utilities/loadable';
import { CasePanelLoader } from '../../../components/Loaders/PageLoader';
import { withRouteGuard } from '../../error/RouteGuard';
import ErrorPage from '../../error/ErrorPage';
import { userPermissionStorage } from '../../../app/stores/storage/storage';
import { bankruptcyPermissions } from '../../../components/layout/Menu/ReferenceMenu/permissions';

// Use *relative* route segments (NO leading slash)
export enum BankruptcyCaseDetailsRoutes {
  CaseDetails = 'case-details',
  CreateCase = 'new', // relative to /bankruptcy (outside :id scope)
}

const userPermission = userPermissionStorage.get();
const permission = userPermission
  ? bankruptcyPermissions(userPermission)
  : false;

const LoadableCaseDetailsPage = loadable(() => import('./Edit/index'), {
  fallback: <CasePanelLoader />,
});


const BankruptcyCaseDetailsPage = withRouteGuard(LoadableCaseDetailsPage, true);

// ⚡ Properly nested routes
export const bankruptcyCaseDetailsRoutes = [
  // ⤷ /bankruptcy/:id/case-details
  {
    path: BankruptcyCaseDetailsRoutes.CaseDetails,
    element: <BankruptcyCaseDetailsPage />,
    errorElement: <ErrorPage />,
  },

];

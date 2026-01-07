import { loadable } from '../../../app/utilities/loadable';
import { FormPageLoader, CardPageLoader } from '../../../components/Loaders/PageLoader';
import { withRouteGuard } from '../../error/RouteGuard';
import { userPermissionStorage } from '../../../app/stores/storage/storage';
import { bankruptcyPermissions } from '../../../components/layout/Menu/ReferenceMenu/permissions';
import ErrorPage from '../../error/ErrorPage';

// --------------------- Permissions ---------------------
const userPermission = userPermissionStorage.get();
const permission = userPermission ? bankruptcyPermissions(userPermission) : false;

// --------------------- Lazy-loaded pages ---------------------
const LoadableList = loadable(() => import('./CourtList'), { fallback: <CardPageLoader /> });
const LoadableEdit = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });
const LoadableNew = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });

// --------------------- Wrapped with RouteGuard HOC ---------------------
const BankruptcyCourtListPage = withRouteGuard(LoadableList, permission);
const BankruptcyCourtEditPage = withRouteGuard(LoadableEdit, permission);
const BankruptcyCourtNewPage = withRouteGuard(LoadableNew, permission);

// --------------------- Route paths ---------------------
export enum BankruptcyCourtPath {
    List = '/bankruptcy/bankruptcy-courts',
    View = '/bankruptcy/bankruptcy-courts/:id',
    New = '/bankruptcy/bankruptcy-courts/new',
}

// --------------------- Routes ---------------------
export const staticBankruptcyCourtRoutes = [
    {
        path: "bankruptcy-courts",
        element: <BankruptcyCourtListPage />,
        errorElement: <ErrorPage />,
    },
    {
        path: 'bankruptcy-courts/:id',
        element: <BankruptcyCourtEditPage />,
        errorElement: <ErrorPage />,
    },
    {
        path: 'bankruptcy-courts/new',
        element: <BankruptcyCourtNewPage />,
        errorElement: <ErrorPage />,
    },
];

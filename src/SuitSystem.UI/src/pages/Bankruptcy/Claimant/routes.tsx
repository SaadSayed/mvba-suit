import { Route } from 'react-router-dom';
import { loadable } from '../../../app/utilities/loadable';
import {
    CasePanelLoader,
    ListPageLoader,
    TablePageLoader
} from '../../../components/Loaders/PageLoader';
import RouteGuard, { withRouteGuard } from '../../error/RouteGuard';
import ErrorPage from '../../error/ErrorPage';
import { bankruptcyPermissions } from '../../../components/layout/Menu/ReferenceMenu/permissions';
import { userPermissionStorage } from '../../../app/stores/storage/storage';

export enum BankruptcyClaimantsRoutes {
    List = '/bankruptcy/:id/claimants',
    View = '/bankruptcy/:id/claimants/:id2',
    New = '/bankruptcy/:id/claimants/new'
}

// 🔐 Determine permission
const userPermission = userPermissionStorage.get();
const permission = userPermission
    ? bankruptcyPermissions(userPermission)
    : false;

// 🌀 Lazy-load route pages
const LoadableList = loadable(() => import('./List'), {
    fallback: <TablePageLoader />
});

const LoadableView = loadable(() => import('./Edit'), {
    fallback: <CasePanelLoader />
});

const LoadableNew = loadable(() => import('./New'), {
    fallback: <ListPageLoader />
});

// 🧱 Wrap components with RouteGuard (v7-compatible)
const BankruptcyClaimantsListPage = withRouteGuard(LoadableList, true);
const BankruptcyClaimantsViewPage = withRouteGuard(LoadableView, true);
const BankruptcyClaimantsNewPage = withRouteGuard(LoadableNew, permission);

// 🗺️ Define routes (v7 syntax)
export const bankruptcyClaimantsRoutes = [
        {
        path: 'claimants/:id2',
        element: <BankruptcyClaimantsViewPage />,
        errorElement: <ErrorPage />
    },
    {
        path: 'claimants',
        element: <BankruptcyClaimantsListPage />,
        errorElement: <ErrorPage />
    },
        {
        path: 'claimants/new',
        element: <BankruptcyClaimantsNewPage />,
        errorElement: <ErrorPage />
    },


];

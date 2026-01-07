import { Route } from "react-router-dom";
import { ListPageLoader } from '../../../../components/Loaders/PageLoader';
import { loadable } from '../../../../app/utilities/loadable';
import { userPermissionStorage } from '../../../../app/stores/storage/storage';
import { withRouteGuard } from '../../../error/RouteGuard';
import InternalServerError from '../../../error/InternalServerError';

// --------------------- Permissions ---------------------
const canChangeLookupData = userPermissionStorage.get()?.canChangeLookupData ?? false;
const canManageDataloads = userPermissionStorage.get()?.canManageDataloads ?? false;
const isAdmin = userPermissionStorage.get()?.isAdmin ?? false;
const permission = canChangeLookupData || canManageDataloads || isAdmin;

// --------------------- Lazy-loaded pages ---------------------
const LoadableHoldList = loadable(() => import('./List'), { fallback: <ListPageLoader /> });
const LoadableNewHold = loadable(() => import('./New'), { fallback: <ListPageLoader /> });
const LoadableEditHold = loadable(() => import('./Edit'), { fallback: <ListPageLoader /> });

// --------------------- Wrapped with RouteGuard HOC ---------------------
const HoldListPage = withRouteGuard(LoadableHoldList, permission);
const NewHoldPage = withRouteGuard(LoadableNewHold, permission);
const EditHoldPage = withRouteGuard(LoadableEditHold, permission);

// --------------------- Route paths ---------------------
export enum HoldsRoutePath {
    Holds = '/holds',
    NewHold = '/holds/new',
    EditHold = '/holds/:id',
}

// --------------------- Routes ---------------------
export const holdsRoutes = [
    {
        path: "holds",
        element: <HoldListPage />,
        errorElement: <InternalServerError />
    },
    {
        path: "holds/new",
        element: <NewHoldPage />,
        errorElement: <InternalServerError />
    },
    {
        path: "holds/:id",
        element: <EditHoldPage />,
        errorElement: <InternalServerError />
    }
];

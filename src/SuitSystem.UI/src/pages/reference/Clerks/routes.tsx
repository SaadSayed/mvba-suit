import { Route } from "react-router-dom";
import { loadable } from '../../../app/utilities/loadable';
import {
    ListPageLoader,
    FormPageLoader,
    CardPageLoader
} from '../../../components/Loaders/PageLoader';
import { withRouteGuard } from '../../error/RouteGuard';
import InternalServerError from '../../error/InternalServerError';
import { userPermissionStorage } from '../../../app/stores/storage/storage';
import { userHasReferencePageEditPermission } from '../userPermissions';

// --------------------- Permissions ---------------------
const userPermission = userPermissionStorage.get();
const clerkEditPermission = userPermission
    ? userHasReferencePageEditPermission(userPermission)
    : false;

// --------------------- Lazy-loaded pages ---------------------
const LoadableClerksList = loadable(() => import('./'), {
    fallback: <CardPageLoader />
});
const LoadableNewClerk = loadable(() => import('./Edit'), {
    fallback: <FormPageLoader />
});
const LoadableEditClerk = loadable(() => import('./Edit'), {
    fallback: <FormPageLoader />
});

// --------------------- Wrapped with RouteGuard HOC ---------------------
const ClerksListPage = withRouteGuard(LoadableClerksList, true);
const NewClerkPage = withRouteGuard(LoadableNewClerk, clerkEditPermission);
const EditClerkPage = withRouteGuard(LoadableEditClerk, true);

// --------------------- Route paths ---------------------
export enum ClerkRoutePath {
    Clerks = '/clerks',
    NewClerk = '/clerks/new',
    EditClerk = '/clerks/:id'
}

// --------------------- Routes ---------------------
export const staticClerkRoutes = [
    {
        path: ClerkRoutePath.Clerks,
        element: <ClerksListPage />,
        errorElement: <InternalServerError />
    },
    {
        path: ClerkRoutePath.NewClerk,
        element: <NewClerkPage />,
        errorElement: <InternalServerError />
    },
    {
        path: ClerkRoutePath.EditClerk,
        element: <EditClerkPage />,
        errorElement: <InternalServerError />
    }
]

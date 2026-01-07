import { Route } from "react-router-dom";
import { loadable } from '../../../app/utilities/loadable';
import { FormPageLoader, CardPageLoader } from '../../../components/Loaders/PageLoader';
import { withRouteGuard } from '../../error/RouteGuard';
import InternalServerError from '../../error/InternalServerError';
import { userPermissionStorage } from '../../../app/stores/storage/storage';
import { userHasReferencePageEditPermission } from '../userPermissions';

// --------------------- Permissions ---------------------
const permissions = userPermissionStorage.get();
const coPlaintiffPermission = permissions ? userHasReferencePageEditPermission(permissions) : false;

// --------------------- Lazy-loaded pages ---------------------
const LoadableCoPlaintiffsList = loadable(() => import('./'), { fallback: <CardPageLoader /> });
const LoadableNewCoPlaintiff = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });
const LoadableEditCoPlaintiff = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });

// --------------------- Wrapped with RouteGuard ---------------------
const CoPlaintiffsListPage = withRouteGuard(LoadableCoPlaintiffsList, coPlaintiffPermission);
const CoPlaintiffNewPage = withRouteGuard(LoadableNewCoPlaintiff, coPlaintiffPermission);
const CoPlaintiffEditPage = withRouteGuard(LoadableEditCoPlaintiff, coPlaintiffPermission);

// --------------------- Route paths ---------------------
export enum CoPlaintiffRoutePath {
    ListCoPlaintiffs = '/coplaintiffs',
    NewCoPlaintiff = '/coplaintiffs/new',
    EditCoPlaintiff = '/coplaintiffs/:id',
}

// --------------------- Routes ---------------------
export const staticCoPlaintiffRoutes = [
    {
        path: "coplaintiffs",
        element: <CoPlaintiffsListPage />,
        errorElement: <InternalServerError />,
    },
    {
        path: "coplaintiffs/new",
        element: <CoPlaintiffNewPage />,
        errorElement: <InternalServerError />,
    },
    {
        path: "coplaintiffs/:id",
        element: <CoPlaintiffEditPage />,
        errorElement: <InternalServerError />,
    },
];

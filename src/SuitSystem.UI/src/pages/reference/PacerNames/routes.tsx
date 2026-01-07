import { Route } from "react-router-dom";
import { ListPageLoader, FormPageLoader } from '../../../components/Loaders/PageLoader';
import InternalServerError from '../../error/InternalServerError';
import { userPermissionStorage } from '../../../app/stores/storage/storage';
import { withRouteGuard } from '../../error/RouteGuard';
import { loadable } from '../../../app/utilities/loadable';
import { bankruptcyPermissions } from '../../../components/layout/Menu/ReferenceMenu/permissions';

// --------------------- Permissions ---------------------
const userPermission = userPermissionStorage.get();
const permission = userPermission ? bankruptcyPermissions(userPermission) : false;

// --------------------- Lazy-loaded pages ---------------------
const LoadableList = loadable(() => import('./PacerList'), { fallback: <ListPageLoader /> });
const LoadableEdit = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });
const LoadableNew = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });

// --------------------- Wrapped with RouteGuard ---------------------
const PacerListPage = withRouteGuard(LoadableList, permission);
const PacerEditPage = withRouteGuard(LoadableEdit, permission);
const PacerNewPage = withRouteGuard(LoadableNew, permission);

// --------------------- Route paths ---------------------
export enum PacerNamePath {
    List = '/bankruptcy/pacer-names',
    View = '/bankruptcy/pacer-names/:id',
    New = '/bankruptcy/pacer-names/new'
}

// --------------------- Routes ---------------------
export const staticPacerNameRoutes = [
    {
        id: 'ListPacerNames',
        path: "pacer-names",
        element: <PacerListPage />,
        errorElement: <InternalServerError />
    },
    {
        id: 'ViewPacerNames',
        path: "pacer-names/:id",
        element: <PacerEditPage />,
        errorElement: <InternalServerError />
    },
    {
        id: 'NewPacerNames',
        path: "pacer-names/new",
        element: <PacerNewPage />,
        errorElement: <InternalServerError />
    }
];

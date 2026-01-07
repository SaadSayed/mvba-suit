import { Route } from "react-router-dom";
import { ListPageLoader, FormPageLoader, CardPageLoader } from '../../../components/Loaders/PageLoader';
import InternalServerError from '../../error/InternalServerError';
import { userPermissionStorage } from '../../../app/stores/storage/storage';
import { withRouteGuard } from '../../error/RouteGuard';
import { loadable } from '../../../app/utilities/loadable';
import { userHasReferencePageEditPermission } from '../userPermissions';

// --------------------- Permissions ---------------------
const userPermission = userPermissionStorage.get();
export const newspaperEditPermission = userPermission
    ? userHasReferencePageEditPermission(userPermission)
    : false;

// --------------------- Lazy-loaded pages ---------------------
const LoadableNewspapersList = loadable(() => import('.'), { fallback: <CardPageLoader /> });
const LoadableNewNewspaper = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });
const LoadableEditNewspaper = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });

// --------------------- Wrapped with RouteGuard ---------------------
const NewspapersListPage = withRouteGuard(LoadableNewspapersList, true);
const NewNewspaperPage = withRouteGuard(LoadableNewNewspaper, newspaperEditPermission);
const EditNewspaperPage = withRouteGuard(LoadableEditNewspaper, true);

// --------------------- Route paths ---------------------
export enum NewspaperRoutePath {
    ListNewspapers = '/newspapers',
    NewNewspaper = '/newspapers/new',
    EditNewspaper = '/newspapers/:id',
}

// --------------------- Routes ---------------------
export const staticNewspaperRoutes = [
    {
        id: 'ListNewspapers',
        path: "newspapers",
        Component: NewspapersListPage,
        errorElement: <InternalServerError />,
    },
    {
        id: 'NewNewspaper',
        path: "newspapers/new",
        Component: NewNewspaperPage,
        errorElement: <InternalServerError />,
    },
    {
        id: 'EditNewspaper',
        path: "newspapers/:id",
        Component: EditNewspaperPage,
        errorElement: <InternalServerError />,
    },
];
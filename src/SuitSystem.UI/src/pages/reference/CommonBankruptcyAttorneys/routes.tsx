import { Route } from "react-router-dom";
import { loadable } from '../../../app/utilities/loadable';
import { FormPageLoader, CardPageLoader } from '../../../components/Loaders/PageLoader';
import { withRouteGuard } from '../../error/RouteGuard';
import ErrorPage from '../../error/ErrorPage';
import { userPermissionStorage } from "../../../app/stores/storage/storage";
import { bankruptcyChangeDataPermissions } from "../../../components/layout/Menu/ReferenceMenu/permissions";

const permissions = userPermissionStorage.get()
const canEdit = permissions ? bankruptcyChangeDataPermissions(permissions) : false;

// --------------------- Lazy-loaded pages ---------------------
const LoadableList = loadable(() => import('./AttorneyList'), { fallback: <CardPageLoader /> });
const LoadableEdit = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });
const LoadableNew = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });

// --------------------- Wrapped with RouteGuard HOC ---------------------
const CommonBankruptcyAttorneyListPage = withRouteGuard(LoadableList, true);
const CommonBankruptcyAttorneyEditPage = withRouteGuard(LoadableEdit, true);
const CommonBankruptcyAttorneyNewPage = withRouteGuard(LoadableNew, canEdit);

// --------------------- Route paths ---------------------
export enum CommonBankruptcyAttorneyPath {
    List = '/bankruptcy/common-attorneys',
    View = '/bankruptcy/common-attorneys/:id',
    New = '/bankruptcy/common-attorneys/new',
}

// --------------------- Routes ---------------------
export const staticCommonBankruptcyAttorneyRoutes = [
    {
        id: "ListCommonBankruptcyAttorneys",
        path: "common-attorneys",
        element: <CommonBankruptcyAttorneyListPage />,
        errorElement: <ErrorPage />,
    },
    {
        id: "ViewCommonBankruptcyAttorney",
        path: "common-attorneys/:id",
        element: <CommonBankruptcyAttorneyEditPage />,
        errorElement: <ErrorPage />,
    },
    {
        id: "NewCommonBankruptcyAttorney",
        path: "common-attorneys/new",
        element: <CommonBankruptcyAttorneyNewPage />,
        errorElement: <ErrorPage />,
    },
];


import { Route } from "react-router-dom";
import { loadable } from '../../../app/utilities/loadable';
import { FormPageLoader, CardPageLoader } from '../../../components/Loaders/PageLoader';
import { withRouteGuard } from '../../error/RouteGuard';
import ErrorPage from '../../error/ErrorPage';
import { RouteObject } from "react-router-dom";
import { userPermissionStorage } from "../../../app/stores/storage/storage";
import { bankruptcyChangeDataPermissions } from "../../../components/layout/Menu/ReferenceMenu/permissions";

const permissions = userPermissionStorage.get()
const canEdit = permissions ? bankruptcyChangeDataPermissions(permissions) : false;

// --------------------- Lazy-loaded pages ---------------------
const LoadableList = loadable(() => import('./TrusteeList'), { fallback: <CardPageLoader /> });
const LoadableEdit = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });
const LoadableNew = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });

// --------------------- Wrapped with RouteGuard HOC ---------------------
const CommonBankruptcyTrusteeListPage = withRouteGuard(LoadableList, true);
const CommonBankruptcyTrusteeEditPage = withRouteGuard(LoadableEdit, true);
const CommonBankruptcyTrusteeNewPage = withRouteGuard(LoadableNew, canEdit);

// --------------------- Route paths ---------------------
export enum CommonBankruptcyTrusteePath {
    List = '/bankruptcy/common-trustees',
    View = '/bankruptcy/common-trustees/:id',
    New = '/bankruptcy/common-trustees/new',
}

// --------------------- Routes ---------------------
export const staticCommonBankruptcyTrusteeRoutes: RouteObject[] = [
    {
        path: "common-trustees",
        element: <CommonBankruptcyTrusteeListPage />,
        errorElement: <ErrorPage />,
    },
    {
        path: "common-trustees/:id",
        element: <CommonBankruptcyTrusteeEditPage />,
        errorElement: <ErrorPage />,
    },
    {
        path: "common-trustees/new",
        element: <CommonBankruptcyTrusteeNewPage />,
        errorElement: <ErrorPage />,
    },
];


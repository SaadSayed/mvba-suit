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
const LoadableList = loadable(() => import('./ClaimAgentList'), { fallback: <CardPageLoader /> });
const LoadableEdit = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });
const LoadableNew = loadable(() => import('./Edit'), { fallback: <FormPageLoader /> });

// --------------------- Wrapped with RouteGuard HOC ---------------------
const ClaimAgentsListPage = withRouteGuard(LoadableList, true);
const ClaimAgentsEditPage = withRouteGuard(LoadableEdit, true);
const ClaimAgentsNewPage = withRouteGuard(LoadableNew, canEdit);

// --------------------- Route paths ---------------------
export enum ClaimAgentsPath {
    List = '/bankruptcy/claims-agents',
    View = '/bankruptcy/claims-agents/:id',
    New = '/bankruptcy/claims-agents/new',
}

// --------------------- Routes ---------------------
export const staticClaimAgentsRoutes = [
    {
        id: 'ListClaimsAgents',
        path: 'claims-agents',
        element: <ClaimAgentsListPage />,
        errorElement: <ErrorPage />,
    },
    {
        id: 'ViewClaimsAgent',
        path: 'claims-agents/:id',
        element: <ClaimAgentsEditPage />,
        errorElement: <ErrorPage />,
    },
    {
        id: 'NewClaimsAgent',
        path: 'claims-agents/new',
        element: <ClaimAgentsNewPage />,
        errorElement: <ErrorPage />,
    },
];  

import { Route } from 'react-router-dom';
import { loadable } from '../../../app/utilities/loadable';
import {
    CasePanelLoader,
    TablePageLoader
} from '../../../components/Loaders/PageLoader';
import { withRouteGuard } from '../../error/RouteGuard';
import ErrorPage from '../../error/ErrorPage';
import { bankruptcyPermissions } from '../../../components/layout/Menu/ReferenceMenu/permissions';
import { userPermissionStorage } from '../../../app/stores/storage/storage';

// 🧭 Permissions
const userPermission = userPermissionStorage.get();
const permission = userPermission
    ? bankruptcyPermissions(userPermission)
    : false;

// 🌀 Lazy-loaded pages
const LoadableList = loadable(() => import('./List/index'), {
    fallback: <TablePageLoader />
});
const LoadableView = loadable(() => import('./Edit/index'), {
    fallback: <CasePanelLoader />
});

// 🧱 Guarded route components
const BankruptcyParticipantListPage = withRouteGuard(LoadableList, true);
const BankruptcyParticipantViewPage = withRouteGuard(LoadableView, true);
const BankruptcyParticipantNewPage = withRouteGuard(LoadableView, permission);

// 🗺️ Nested route configuration (v7-style)
export const bankruptcyParticipantRoutes = [
    //→ /bankruptcy/:id/participants
    {
        path: 'participants',
        element: <BankruptcyParticipantListPage />,
        errorElement: <ErrorPage />
    },
    // → /bankruptcy/:id/participants/:id2
    {
        path: 'participants/:id2',
        element: <BankruptcyParticipantViewPage />,
        errorElement: <ErrorPage />
    },

    // → /bankruptcy/:id/participants/new
    {
        path: 'participants/new',
        element: <BankruptcyParticipantNewPage />,
        errorElement: <ErrorPage />
    }
];

export enum BankruptcyParticipantRoutes {
    List = '/bankruptcy/:id/participants',
    View = '/bankruptcy/:id/participants/:id2',
    New = '/bankruptcy/:id/participants/new'
}

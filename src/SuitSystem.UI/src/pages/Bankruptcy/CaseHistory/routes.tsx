import { Route } from 'react-router-dom';
import { loadable } from '../../../app/utilities/loadable';
import {
    CardPageLoader,
    TablePageLoader
} from '../../../components/Loaders/PageLoader';
import { withRouteGuard } from '../../error/RouteGuard';
import ErrorPage from '../../error/ErrorPage';
import { bankruptcyPermissions } from '../../../components/layout/Menu/ReferenceMenu/permissions';
import { userPermissionStorage } from '../../../app/stores/storage/storage';

// 🧭 Resolve user permissions
const userPermission = userPermissionStorage.get();
const permission = userPermission
    ? bankruptcyPermissions(userPermission)
    : false;

// 🌀 Loadable pages
const LoadableHistoryPage = loadable(() => import('./List/index'), {
    fallback: <TablePageLoader />
});
const LoadableCommentPage = loadable(() => import('./Edit/index'), {
    fallback: <CardPageLoader />
});
const LoadableNewCommentPage = loadable(() => import('./Edit/index'), {
    fallback: <CardPageLoader />
});

// 🧱 Guarded routes
const BankruptcyCaseHistoryPage = withRouteGuard(LoadableHistoryPage, true);
const BankruptcyCaseHistoryCommentEditPage = withRouteGuard(
    LoadableCommentPage,
    permission
);
const BankruptcyCaseHistoryCommentNewPage = withRouteGuard(
    LoadableNewCommentPage,
    permission
);

// 🗺️ Route configuration 
export const bankruptcyCaseHistoryRoutes = [
    // → /bankruptcy/:id/history
    {
        path: 'history',
        element: <BankruptcyCaseHistoryPage />,
        errorElement: <ErrorPage />
    },

    // → /bankruptcy/:id/history/:id2
    {
        path: 'history/:id2',
        element: <BankruptcyCaseHistoryCommentEditPage />,
        errorElement: <ErrorPage />
    },

    // → /bankruptcy/:id/history/new
    {
        path: 'history/new',
        element: <BankruptcyCaseHistoryCommentNewPage />,
        errorElement: <ErrorPage />
    }
];

export enum BankruptcyCaseHistoryRoutes {
    CaseHistory = '/bankruptcy/:id/history',
    CaseHistoryCommentEdit = '/bankruptcy/:id/history/:id2',
    CaseHistoryCommentNew = '/bankruptcy/:id/history/new'
}

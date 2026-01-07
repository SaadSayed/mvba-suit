import { Route } from "react-router-dom";
import { loadable } from '../../app/utilities/loadable';
import { ListPageLoader } from '../../components/Loaders/PageLoader';
import { withRouteGuard } from '../error/RouteGuard';
import ErrorPage from '../error/ErrorPage';

export enum NotificationsRoutePath {
    Notifications = '/notifications',
}

// Lazy-loaded page
const LoadableListPage = loadable(() => import(`./index`), {
    fallback: <ListPageLoader />,
});

// Wrapped with RouteGuard HOC
const NotificationsPage = withRouteGuard(LoadableListPage, true);

// Route definition (v7)
export const notificationRoutes = [
    {
        path: "notifications",
        element: <NotificationsPage />,
        errorElement: <ErrorPage />,
    }
];
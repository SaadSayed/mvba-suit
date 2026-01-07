import { Route } from "react-router-dom";
import { loadable } from '../../app/utilities/loadable';
import { ListPageLoader } from '../../components/Loaders/PageLoader';
import { withRouteGuard } from '../error/RouteGuard';
import ErrorPage from '../error/ErrorPage';

export enum ReportRoutes {
    Home = '/reports',
}

const LoadableHomePage = loadable(() => import('./index'), {
    fallback: <ListPageLoader />,
});

const ReportHomePage = withRouteGuard(LoadableHomePage, true);

export const reportRoutes = [
    {
        path: "reports",
        element: <ReportHomePage />,
        errorElement: <ErrorPage />,
    },
];

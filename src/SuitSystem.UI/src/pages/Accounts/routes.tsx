import { Route } from "react-router-dom";
import { loadable } from '../../app/utilities/loadable';
import { ListPageLoader } from '../../components/Loaders/PageLoader';
import { withRouteGuard } from '../error/RouteGuard';
import ErrorPage from '../error/ErrorPage';

export enum AccountRoutes {
    Home = '/accounts'
}

const LoadableHomePage = loadable(() => import('./index'), {
    fallback: <ListPageLoader />
});

// Wrap with route guard
const AccountHomePage = withRouteGuard(LoadableHomePage, true);

export const accountRoutes = [
    {
        path: "accounts",
        element: <AccountHomePage />,
        errorElement: <ErrorPage />
    }
];

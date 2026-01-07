import { Route } from "react-router-dom";
import { loadable } from '../../app/utilities/loadable';
import { ListPageLoader } from '../../components/Loaders/PageLoader';
import { withRouteGuard } from '../error/RouteGuard';
import ErrorPage from '../error/ErrorPage';

export enum AngularSuitRoutes {
    SuiteCase = '#/suitCase/' // append id
}

export enum SuitRoutes {
    Home = '/suits'
}

const LoadableHomePage = loadable(() => import('./index'), {
    fallback: <ListPageLoader />,
});

// Wrap with route guard
const SuitHomePage = withRouteGuard(LoadableHomePage, true);

export const suitRoutes = [
   {
     
        path: 'suits',
        element: <SuitHomePage />,
        errorElement: <ErrorPage />
   }
]

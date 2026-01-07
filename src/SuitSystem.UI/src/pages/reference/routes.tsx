import { RouteObject } from 'react-router-dom';
import ErrorPage from '../error/ErrorPage';

import { suitReferenceRoutes } from './suitReferenceRoutes';
import { adminReferenceRoutes } from './admin/adminReferenceRoutes';
import ReferenceHome from './index';
// --------------------- Reference Home ---------------------
export enum ReferenceRoutes {
    Home = '/reference'
}

// --------------------- Routes ---------------------
export const referenceRoutes: RouteObject[] = [
    ...suitReferenceRoutes,
    ...adminReferenceRoutes,
    {
        path: 'reference',
        element: <ReferenceHome />,
        errorElement: <ErrorPage />
    }
];

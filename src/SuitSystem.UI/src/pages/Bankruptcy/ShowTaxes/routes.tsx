import ErrorPage from '../../error/ErrorPage';
import ShowTaxes from './List';

export const showTaxesRoutes = [
    {
        path: 'update-taxes',
        element: <ShowTaxes />,
        errorElement: <ErrorPage />
    }
];

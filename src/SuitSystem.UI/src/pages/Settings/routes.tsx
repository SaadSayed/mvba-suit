import { Route, RouteObject } from "react-router-dom";
import { loadable } from '../../app/utilities/loadable';
import { FormPageLoader } from '../../components/Loaders/PageLoader';
import { withRouteGuard } from '../error/RouteGuard';
import ErrorPage from '../error/ErrorPage';

export enum SettingsRoutePath {
    General = '/settings/general',
    Profile = '/settings/profile',
    Accessibility = '/settings/accessibility',
    Permissions = '/settings/permissions',
}

const LoadableSettingsProfile = loadable(() => import('./Profile'), {
    fallback: <FormPageLoader />,
});

const LoadableSettingsAppearance = loadable(() => import('./Appearance'), {
    fallback: <FormPageLoader />,
});

const LoadableSettingsPermissions = loadable(() => import('./Permissions'), {
    fallback: <FormPageLoader />,
});

// Wrap with route guard (permission = true for simplicity; adjust if needed)
const SettingsProfilePage = withRouteGuard(LoadableSettingsProfile, true);
const SettingsAppearancePage = withRouteGuard(LoadableSettingsAppearance, true);
const SettingsPermissionsPage = withRouteGuard(LoadableSettingsPermissions, true);

export const staticSettingsRoutes: RouteObject[] = [
    {
        path: "settings/profile",
        Component: SettingsProfilePage,
        errorElement: <ErrorPage />,
    },
    {
        path: "settings/accessibility",
        Component: SettingsAppearancePage,
        errorElement: <ErrorPage />,
    },
    {
        path: "settings/permissions",
        Component: SettingsPermissionsPage,
        errorElement: <ErrorPage />,
    },
];

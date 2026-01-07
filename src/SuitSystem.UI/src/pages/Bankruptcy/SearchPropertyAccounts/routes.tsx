import { Route } from "react-router-dom";
import { userPermissionStorage } from "../../../app/stores/storage/storage";
import { loadable } from "../../../app/utilities/loadable";
import { bankruptcyPermissions } from "../../../components/layout/Menu/ReferenceMenu/permissions";
import { ListPageLoader } from "../../../components/Loaders/PageLoader";
import { withRouteGuard } from "../../error/RouteGuard";
import ErrorPage from "../../error/ErrorPage";

export enum BankruptcySearchPropertyAccountsRoutes {
  Search = "/bankruptcy/:id/tracts/search-property-accounts",
}

// 🔐 Permissions
const userPermission = userPermissionStorage.get();
const permission = userPermission ? bankruptcyPermissions(userPermission) : false;

// 🌀 Lazy-loaded route component
const LoadableSearch = loadable(() => import("./index"), {
  fallback: <ListPageLoader />,
});

// 🧱 Wrap with RouteGuard HOC
const BankruptcySearchPropertyAccountsPage = withRouteGuard(LoadableSearch, permission);

// 🗺️ Define route (v7 style)
export const bankruptcySearchPropertyAccountsRoutes = [
  {

    path: 'tracts/search-property-accounts',
    element: <BankruptcySearchPropertyAccountsPage />,
    errorElement: <ErrorPage />
  }
]

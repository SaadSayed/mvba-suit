import { RouteObject } from "react-router-dom";
import { userPermissionStorage } from "../../../app/stores/storage/storage";
import { loadable } from "../../../app/utilities/loadable";
import { bankruptcyPermissions } from "../../../components/layout/Menu/ReferenceMenu/permissions";
import { TablePageLoader } from "../../../components/Loaders/PageLoader";
import { withRouteGuard } from "../../error/RouteGuard";
import ErrorPage from "../../error/ErrorPage";

// 🔐 Permissions
const userPermission = userPermissionStorage.get();
const permission = userPermission ? bankruptcyPermissions(userPermission) : false;

// 🌀 Lazy-loaded route components
const LoadableList = loadable(() => import("./List/index"), {
  fallback: <TablePageLoader />,
});

const LoadableSearch = loadable(() => import("./Search/index"), {
  fallback: <TablePageLoader />,
});

// 🧱 Wrap pages with RouteGuard
const LinkedSuitsListPage = withRouteGuard(LoadableList, true);
const LinkedSuitsSearchPage = withRouteGuard(LoadableSearch, permission);

// 🗺️ Define routes (React Router v7 route object syntax)
export const linkedSuitsRoutes: RouteObject[] = [
  {
    path: "linked-suits",
    Component: LinkedSuitsListPage,
    errorElement: <ErrorPage />,
  },
  {
    path: "linked-suits/search",
    Component: LinkedSuitsSearchPage,
    errorElement: <ErrorPage />,
  },
];

export enum LinkedSuitsRoutes {
  List = "/bankruptcy/:id/linked-suits",
  Search = "/bankruptcy/:id/linked-suits/search",
}

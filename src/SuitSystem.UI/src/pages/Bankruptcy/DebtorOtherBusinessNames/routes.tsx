import { Route } from "react-router-dom";
import { userPermissionStorage } from "../../../app/stores/storage/storage";
import { loadable } from "../../../app/utilities/loadable";
import { bankruptcyPermissions } from "../../../components/layout/Menu/ReferenceMenu/permissions";
import { CardPageLoader } from "../../../components/Loaders/PageLoader";
import RouteGuard, { withRouteGuard } from "../../error/RouteGuard";
import ErrorPage from "../../error/ErrorPage";

export enum BankruptcyDebtorOtherBusinessNamesRoutes {
  View = "/bankruptcy/:id/debtor-other-business-names",
}

// 🔐 Check permissions
const userPermission = userPermissionStorage.get();
const permission = userPermission ? bankruptcyPermissions(userPermission) : false;

// 🌀 Lazy-load the page
const LoadableView = loadable(() => import("./Edit"), {
  fallback: <CardPageLoader />,
});

// 🧱 Wrap with route guard (v7-compatible)
const BankruptcyDebtorOtherBusinessNamesPage = withRouteGuard(LoadableView, permission);

// 🗺️ Define route (v7 syntax)
export const bankruptcyDebtorOtherBusinessNamesRoutes = [
  {
    id: "BankruptcyDebtorOtherBusinessNamesView",
    path: "debtor-other-business-names",
    element: <BankruptcyDebtorOtherBusinessNamesPage />,
    errorElement: <ErrorPage />,
  },
];
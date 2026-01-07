import { loadable } from "../../../app/utilities/loadable";
import { CasePanelLoader, TablePageLoader } from "../../../components/Loaders/PageLoader";
import { withRouteGuard } from "../../error/RouteGuard";
import ErrorPage from "../../error/ErrorPage";
import { bankruptcyPermissions } from "../../../components/layout/Menu/ReferenceMenu/permissions";
import { userPermissionStorage } from "../../../app/stores/storage/storage";

// 🧭 Determine permission
const userPermission = userPermissionStorage.get();
const permission = userPermission ? bankruptcyPermissions(userPermission) : false;

// 🌀 Lazy-load pages with fallbacks
const LoadableList = loadable(() => import("./List"), {
  fallback: <TablePageLoader />,
});

const LoadableView = loadable(() => import("./Edit"), {
  fallback: <CasePanelLoader />,
});

// 🧱 Wrap in route guards
const BankruptcyAttorneyListPage = withRouteGuard(LoadableList, true);
const BankruptcyAttorneyViewPage = withRouteGuard(LoadableView, true);
const BankruptcyAttorneyNewPage = withRouteGuard(LoadableView, permission);

// 🗺️ Define **relative** nested routes (no leading slash!)
export const bankruptcyAttorneyRoutes = [
  // → /bankruptcy/:id/attorneys
  {
    path: "attorneys",
    element: <BankruptcyAttorneyListPage />,
    errorElement: <ErrorPage />,
  },

  // → /bankruptcy/:id/attorneys/:id2
  {
    path: "attorneys/:id2",
    element: <BankruptcyAttorneyViewPage />,
    errorElement: <ErrorPage />,
  },

  // → /bankruptcy/:id/attorneys/new
  {
    path: "attorneys/new",
    element: <BankruptcyAttorneyNewPage />,
    errorElement: <ErrorPage />,
  },
];

export enum BankruptcyAttorneysRoutes {
  List = "/bankruptcy/:id/attorneys",
  View = "/bankruptcy/:id/attorneys/:id2",
  New = "/bankruptcy/:id/attorneys/new",
}
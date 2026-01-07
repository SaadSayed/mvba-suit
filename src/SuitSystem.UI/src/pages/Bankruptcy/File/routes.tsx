import { Route } from "react-router-dom";
import { userPermissionStorage } from "../../../app/stores/storage/storage";
import { loadable } from "../../../app/utilities/loadable";
import { bankruptcyPermissions } from "../../../components/layout/Menu/ReferenceMenu/permissions";
import {
  FormPageLoader,
  TablePageLoader,
} from "../../../components/Loaders/PageLoader";
import RouteGuard, { withRouteGuard } from "../../error/RouteGuard";
import ErrorPage from "../../error/ErrorPage";



// 🔐 Check user permissions
const userPermission = userPermissionStorage.get();
const permission = userPermission ? bankruptcyPermissions(userPermission) : false;

// 🌀 Lazy-load route components
const LoadableList = loadable(() => import("./List/index"), {
  fallback: <TablePageLoader />,
});

const LoadableView = loadable(() => import("./Edit/index"), {
  fallback: <FormPageLoader />,
});

const LoadableUpload = loadable(() => import("./Edit/index"), {
  fallback: <FormPageLoader />,
});

// 🧱 Wrap with RouteGuard (v7-compatible)
const BankruptcyFileListPage = withRouteGuard(LoadableList, true);
const BankruptcyFileViewPage = withRouteGuard(LoadableView, permission);
const BankruptcyFileUploadPage = withRouteGuard(LoadableUpload, permission);

// 🗺️ Define routes (React Router v7 syntax)
export const bankruptcyFileRoutes = [
  {
    path: "files",
    element: <BankruptcyFileListPage />,
    errorElement: <ErrorPage />,
  },
  {
    path: "files/:id2",
    element: <BankruptcyFileViewPage />,
    errorElement: <ErrorPage />,
  },
  {
    path: "files/new",
    element: <BankruptcyFileUploadPage />,
    errorElement: <ErrorPage />,
  },
];


export enum BankruptcyFileRoutes {
  List = "/bankruptcy/:id/files",
  View = "/bankruptcy/:id/files/:id2",
  Upload = "/bankruptcy/:id/files/new",
}
import { Route } from "react-router-dom";
import { FormPageLoader } from "../../components/Loaders/PageLoader";
import { loadable } from "../../app/utilities/loadable";
import { withRouteGuard } from "../error/RouteGuard";
import InternalServerError from "../error/InternalServerError";

export enum RoutePath {
  NewBatch = "/batches/new",
  ChangeActiveBatch = "/batches/change-active-batch",
}

// Permissions
const permission = true;

// Lazy-loaded pages
const LoadableNewBatch = loadable(() => import("./NewBatch"), {
  fallback: <FormPageLoader />,
});

const LoadableChangeActiveBatch = loadable(() => import("./ChangeActiveBatch"), {
  fallback: <FormPageLoader />,
});

// Wrap with RouteGuard HOC
const NewBatchPage = withRouteGuard(LoadableNewBatch, permission);
const ChangeActiveBatchPage = withRouteGuard(LoadableChangeActiveBatch, permission);

// Define routes (React Router v7)
export const batchRoutes = [
  {
    id: "NewBatch",
    path: 'batches/new',
    Component: NewBatchPage,
    errorElement: <InternalServerError />,
  },
  {
    id: "ChangeActiveBatch",
    path: "batches/change-active-batch",
    Component: ChangeActiveBatchPage,
    errorElement: <InternalServerError />,
  },
];

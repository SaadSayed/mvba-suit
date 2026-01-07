import { loadable } from "../../../app/utilities/loadable";
import { FormPageLoader } from "../../../components/Loaders/PageLoader";
import { withRouteGuard } from "../../error/RouteGuard";
import { userPermissionStorage } from "../../../app/stores/storage/storage";
import { bankruptcyPermissions } from "../../../components/layout/Menu/ReferenceMenu/permissions";
import ErrorPage from "../../error/ErrorPage";

// 🔐 Load permissions
const userPermission = userPermissionStorage.get();
const permission = userPermission ? bankruptcyPermissions(userPermission) : false;

// 🌀 Lazy-load pages
const LoadableDocuments = loadable(() => import("./SelectDocuments"), {
  fallback: <FormPageLoader />,
});

const LoadableDetails = loadable(() => import("./Details"), {
  fallback: <FormPageLoader />,
});

const LoadableClaimants = loadable(() => import("./SelectClaimants"), {
  fallback: <FormPageLoader />,
});

const LoadableResults = loadable(() => import("./Results"), {
  fallback: <FormPageLoader />,
});

// 🧱 Wrap with RouteGuard
const DocumentGenerationSelectDocumentsPage = withRouteGuard(LoadableDocuments, permission);
const DocumentGenerationDetailsPage = withRouteGuard(LoadableDetails, permission);
const DocumentGenerationClaimantsPage = withRouteGuard(LoadableClaimants, permission);
const DocumentGenerationResultsPage = withRouteGuard(LoadableResults, permission);

// 🗺️ Define routes as React Router v7 route objects
export const documentGenerationRoutes = [
  {
    key: "BankruptcySelectDocuments",
    path: "document-generation-step-1",
    element: <DocumentGenerationSelectDocumentsPage />,
    errorElement: <ErrorPage />,
  },
  {
    key: "BankruptcyClientLettersDocuments",
    path: "document-generation-step-2",
    element: <DocumentGenerationDetailsPage />,
    errorElement: <ErrorPage />,
  },
  {
    key: "BankruptcyObjectionsAndMotionsDocuments",
    path: "document-generation-step-3",
    element: <DocumentGenerationClaimantsPage />,
    errorElement: <ErrorPage />,
  },
  {
    key: "BankruptcyObjectionsAndMotionsDocumentsResults",
    path: "document-generation-completed",
    element: <DocumentGenerationResultsPage />,
    errorElement: <ErrorPage />,
  },
];

export enum DocumentGenerationRoutes {
  SelectDocuments = "/bankruptcy/:id/document-generation-step-1",
  ProvideDetails = "/bankruptcy/:id/document-generation-step-2",
  SelectClaimantsAndTracts = "/bankruptcy/:id/document-generation-step-3",
  Results = "/bankruptcy/:id/document-generation-completed",
}

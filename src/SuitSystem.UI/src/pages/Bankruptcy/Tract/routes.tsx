import ErrorPage from "../../error/ErrorPage";
import TractLayout from "./TractLayout";

// --- Direct imports for Tract pages ---
import BankruptcyTractListPage from "./List";
import BankruptcyTractViewPage from "./Edit";
import BankruptcyTractBatchListPage from "./BatchAccountList";

// --- Direct imports for Property Account pages ---
import BankruptcyPropertyAccountListPage from "../PropertyAccount/List";
import BankruptcyPropertyAccountViewPage from "../PropertyAccount/Edit";
import BankruptcyPropertyAccountNewPage from "../PropertyAccount/Edit"; // same page for "new"
import BankruptcyPropertyAccountSearchPage from "../PropertyAccount/NewPropertyAccountSearch";
import BankruptcyPropertyAccountBatchListPage from "../PropertyAccount/NewBatchSearch";
import { showTaxesRoutes } from "../ShowTaxes/routes";

// ✅ Object-based route definitions
export const bankruptcyTractRoutes = [
  {
    path: "tracts",
    errorElement: <ErrorPage />,
    children: [
      // /bankruptcy/:id/tracts
      {
        index: true,
        element: <BankruptcyTractListPage />,
        errorElement: <ErrorPage />,
      },

      // /bankruptcy/:id/tracts/new
      {
        path: "new",
        element: <BankruptcyTractViewPage />,
        errorElement: <ErrorPage />,
      },
      ...showTaxesRoutes,

      // /bankruptcy/:id/tracts/batch-account-list
      {
        path: "batch-account-list",
        element: <BankruptcyTractBatchListPage />,
        errorElement: <ErrorPage />,
      },

      // /bankruptcy/:id/tracts/:id2
      {
        path: ":id2",
        element: <TractLayout />,
        errorElement: <ErrorPage />,
        children: [
          {
            index: true,
            element: <BankruptcyTractViewPage />,
            errorElement: <ErrorPage />,
          },

          // Property Accounts nested under :id2
          {
            path: "property-accounts",
            element: <BankruptcyPropertyAccountListPage />,
            errorElement: <ErrorPage />,
          },
          {
            path: "property-accounts/:id3",
            element: <BankruptcyPropertyAccountViewPage />,
            errorElement: <ErrorPage />,
          },
          {
            path: "property-accounts/new",
            element: <BankruptcyPropertyAccountNewPage />,
            errorElement: <ErrorPage />,
          },
          {
            path: "property-accounts/search-property-accounts",
            element: <BankruptcyPropertyAccountSearchPage />,
            errorElement: <ErrorPage />,
          },
          {
            path: "property-accounts/batch-account-list",
            element: <BankruptcyPropertyAccountBatchListPage />,
            errorElement: <ErrorPage />,
          },
        ],
      },
    ],
  },
];

// --- Enum for consistent linking throughout the app ---
export enum BankruptcyTractRoutes {
  List = "/bankruptcy/:id/tracts",
  View = "/bankruptcy/:id/tracts/:id2",
  New = "/bankruptcy/:id/tracts/new",
  BatchAccountList = "/bankruptcy/:id/tracts/batch-account-list",
}

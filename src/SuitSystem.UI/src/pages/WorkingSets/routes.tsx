import { Route } from "react-router-dom";
import { loadable } from "../../app/utilities/loadable";
import { FormPageLoader } from "../../components/Loaders/PageLoader";
import { withRouteGuard } from "../error/RouteGuard";
import InternalServerError from "../error/InternalServerError";

const permission = true;

export enum RoutePath  {
    NewWorkingSet = '/working-sets/new',
    ChangeActiveWorkingSet = '/working-sets/change-active-working-set',
}

const LoadableNewWorkingSet = loadable(() => import(`./NewWorkingSet`), {
    fallback: <FormPageLoader />
});

const LoadableChangeActiveWorkingSet = loadable(() => import(`./ChangeActiveWorkingSet`), {
    fallback: <FormPageLoader />
});

// Wrap with route guard
const NewWorkingSetPage = withRouteGuard(LoadableNewWorkingSet, permission);
const ChangeActiveWorkingSetPage = withRouteGuard(LoadableChangeActiveWorkingSet, permission);

export const workingSetRoutes = [
    {
        path: "working-sets/new",
        element: <NewWorkingSetPage />,
        errorElement: <InternalServerError />,
    },
    {
        path: "working-sets/change-active-working-set",
        element: <ChangeActiveWorkingSetPage />,
        errorElement: <InternalServerError />,
    },
];

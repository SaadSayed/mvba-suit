import ErrorPage from '../error/ErrorPage';

// --------------------- Direct Page Imports ---------------------
import MailoutHomePage from './index';
import {
    CasePanelLoader,
    TablePageLoader
} from '../../components/Loaders/PageLoader';
import { loadable } from '../../app/utilities/loadable';
import { userPermissionStorage } from '../../app/stores/storage/storage';
import { withRouteGuard } from '../error/RouteGuard';
import WorkOrderLayout from './WorkOrders/WorkOrderLayout';
import WorkOrderTemplateLayout from './WorkOrders/WorkOrderTemplateLayout';

const userPermission = userPermissionStorage.get();
const permission = userPermission ? userPermission.isAdmin : false;

// --------------------- Enum for Paths ---------------------
export enum RoutePath {
    Home = '/mailouts',

    // Letter Templates
    NewLetterTemplate = '/mailouts/letter-templates/new',
    EditLetterTemplate = '/mailouts/letter-templates/:id',
    LetterTemplates = '/mailouts/letter-templates',

    // Work Orders
    WorkOrders = '/mailouts/work-orders',
    EditWorkOrder = '/mailouts/work-orders/:id',
    SetupWorkOrder = '/mailouts/work-order-create',
    GenerateMassmail = '/mailouts/work-orders/:id/generate-massmail',
    WorkOrderEvents = '/mailouts/work-orders/:id/event-history',
    WorkOrderEventDetails = '/mailouts/work-orders/:id/event-history/:workOrderEventId',
    WorkOrderEventSubjurisdictionTaxTable = '/mailouts/work-orders/:id/event-history/:workOrderEventId/subjurisdiction-tax-table',
    WorkOrderEventPropertyAccountsTable = '/mailouts/work-orders/:id/event-history/:workOrderEventId/property-accounts-table',

    // Work Order Files
    WorkOrderFileList = '/mailouts/work-orders/:id/files',
    WorkOrderFileEdit = '/mailouts/work-orders/:id/files/:id2',
    WorkOrderFileUpload = '/mailouts/work-orders/:id/files/new',

    // Jurisdiction Defaults
    JurisdictionDefaults = '/mailouts/jurisdiction-defaults',
    EditJurisdictionDefault = '/mailouts/jurisdiction-defaults/:id',

    // Jurisdiction Letter Defaults
    JuridictionLetterList = '/mailouts/jurisdiction-defaults/:id/letters',
    JurisdictionLetterEdit = '/mailouts/jurisdiction-defaults/:id/letters/:letterId',
    JurisdictionLetterSetup = '/mailouts/jurisdiction-defaults/letter-create',

    // Mass Actions
    MassActions = '/mailouts/mass-actions',
    GenerateSampleLetters = '/mailouts/mass-actions/generate-sample-letters'
}

// 🌀 Loadable pages

// Letter Templates
const LoadableLetterTemplateListPage = loadable(
    () => import('./LetterTemplates/List'),
    {
        fallback: <TablePageLoader />
    }
);
const LoadableLetterTemplatePage = loadable(
    () => import('./LetterTemplates/LetterTemplate'),
    {
        fallback: <CasePanelLoader />
    }
);

// Jurisdiction Defaults
const LoadableJurisdictionListPage = loadable(
    () => import('./JurisdictionDefaults/List'),
    {
        fallback: <TablePageLoader />
    }
);
const LoadableJurisdictionDefaultEditPage = loadable(
    () => import('./JurisdictionDefaults/DefaultSettings'),
    {
        fallback: <CasePanelLoader />
    }
);
const LoadableJurisdictionLetterListPage = loadable(
    () => import('./JurisdictionDefaults/LetterSettings'),
    {
        fallback: <TablePageLoader />
    }
);
const LoadableJurisdictionLetterEditPage = loadable(
    () => import('./JurisdictionDefaults/LetterSettings/Form'),
    {
        fallback: <CasePanelLoader />
    }
);
const LoadableJurisdictionLetterSetupPage = loadable(
    () => import('./JurisdictionDefaults/LetterSettings/New'),
    {
        fallback: <CasePanelLoader />
    }
);

// Work Orders
const LoadableWorkOrderListPage = loadable(() => import('./WorkOrders/List'), {
    fallback: <TablePageLoader />
});
const LoadableWorkOrderTemplateEditPage = loadable(
    () => import('./WorkOrders/WorkOrderTemplate'),
    {
        fallback: <CasePanelLoader />
    }
);
const LoadableWorkOrderSetupPage = loadable(
    () => import('./WorkOrders/WorkOrderTemplate/New'),
    {
        fallback: <CasePanelLoader />
    }
);
const LoadableWorkOrderFileListPage = loadable(
    () => import('./WorkOrders/Files'),
    {
        fallback: <TablePageLoader />
    }
);
const LoadableWorkOrderFileEditPage = loadable(
    () => import('./WorkOrders/Files/Edit'),
    {
        fallback: <CasePanelLoader />
    }
);

const LoadableWorkOrderRunHistoryPage = loadable(
    () => import('./WorkOrders/RunHistory/EventList'),
    {
        fallback: <TablePageLoader />
    }
);
const LoadableWorkOrderGenerateMassmailPage = loadable(
    () => import('./WorkOrders/GenerateMassmail'),
    {
        fallback: <CasePanelLoader />
    }
);
const LoadableWorkOrderEventDetailsPage = loadable(
    () => import('./WorkOrders/RunHistory/EventPage/EventDetails'),
    {
        fallback: <CasePanelLoader />
    }
);
const LoadableWorkOrderEventSubjurisdictionTaxTablePage = loadable(
    () => import('./WorkOrders/RunHistory/EventPage/SubjurisdictionTaxTable'),
    {
        fallback: <TablePageLoader />
    }
);
const LoadableWorkOrderEventPropertyAccountsTablePage = loadable(
    () => import('./WorkOrders/RunHistory/EventPage/PropertyAccountsTable'),
    {
        fallback: <TablePageLoader />
    }
);

// Mass Actions
const LoadableMassActionsPage = loadable(() => import('./MassAction'), {
    fallback: <CasePanelLoader />
});
const LoadableGenerateSampleLettersPage = loadable(
    () => import('./MassAction/GenerateSampleLetters'),
    {
        fallback: <CasePanelLoader />
    }
);

// 🧱 Guarded routes

// Letter Templates
const LetterTemplateListPage = withRouteGuard(
    LoadableLetterTemplateListPage,
    permission
);
const LetterTemplatePage = withRouteGuard(
    LoadableLetterTemplatePage,
    permission
);

// Jurisdiction Defaults
const JurisdictionListPage = withRouteGuard(
    LoadableJurisdictionListPage,
    permission
);
const JurisdictionDefaultEditPage = withRouteGuard(
    LoadableJurisdictionDefaultEditPage,
    permission
);
const JurisdictionLetterListPage = withRouteGuard(
    LoadableJurisdictionLetterListPage,
    permission
);
const JurisdictionLetterEditPage = withRouteGuard(
    LoadableJurisdictionLetterEditPage,
    permission
);
const JurisdictionLetterSetupPage = withRouteGuard(
    LoadableJurisdictionLetterSetupPage,
    permission
);

// Work Orders
const WorkOrderListPage = withRouteGuard(LoadableWorkOrderListPage, permission);
const WorkOrderTemplateEditPage = withRouteGuard(
    LoadableWorkOrderTemplateEditPage,
    permission
);
const WorkOrderSetupPage = withRouteGuard(
    LoadableWorkOrderSetupPage,
    permission
);
const WorkOrderFileListPage = withRouteGuard(
    LoadableWorkOrderFileListPage,
    permission
);
const WorkOrderFileEditPage = withRouteGuard(
    LoadableWorkOrderFileEditPage,
    permission
);

const WorkOrderRunHistoryPage = withRouteGuard(
    LoadableWorkOrderRunHistoryPage,
    permission
);
const WorkOrderGenerateMassmailPage = withRouteGuard(
    LoadableWorkOrderGenerateMassmailPage,
    permission
);
const WorkOrderEventDetailsPage = withRouteGuard(
    LoadableWorkOrderEventDetailsPage,
    permission
);
const WorkOrderEventSubjurisdictionTaxTablePage = withRouteGuard(
    LoadableWorkOrderEventSubjurisdictionTaxTablePage,
    permission
);
const WorkOrderEventPropertyAccountsTablePage = withRouteGuard(
    LoadableWorkOrderEventPropertyAccountsTablePage,
    permission
);

// Mass Actions
const MassActionsPage = withRouteGuard(LoadableMassActionsPage, permission);
const GenerateSampleLettersPage = withRouteGuard(
    LoadableGenerateSampleLettersPage,
    permission
);

// 🗺️ Route configuration
export const mailoutRoutes = [
    {
        path: 'mailouts',
        element: <MailoutHomePage />,
        errorElement: <ErrorPage />
    },

    // Letter Templates
    {
        path: 'mailouts/letter-templates',
        element: <LetterTemplateListPage />,
        errorElement: <ErrorPage />
    },
    {
        path: 'mailouts/letter-templates/new',
        element: <LetterTemplatePage />,
        errorElement: <ErrorPage />
    },
    {
        path: 'mailouts/letter-templates/:id',
        element: <LetterTemplatePage />,
        errorElement: <ErrorPage />
    },

    // Jurisdiction Defaults
    {
        path: 'mailouts/jurisdiction-defaults',
        element: <JurisdictionListPage />,
        errorElement: <ErrorPage />
    },
    {
        path: 'mailouts/jurisdiction-defaults/:id',
        element: <JurisdictionDefaultEditPage />,
        errorElement: <ErrorPage />
    },
    {
        path: 'mailouts/jurisdiction-defaults/:id/letters',
        element: <JurisdictionLetterListPage />,
        errorElement: <ErrorPage />
    },
    {
        path: 'mailouts/jurisdiction-defaults/:id/letters/:letterId',
        element: <JurisdictionLetterEditPage />,
        errorElement: <ErrorPage />
    },
    {
        path: 'mailouts/jurisdiction-defaults/letter-create',
        element: <JurisdictionLetterSetupPage />,
        errorElement: <ErrorPage />
    },

    // Mass Actions
    {
        path: 'mailouts/mass-actions',
        element: <MassActionsPage />,
        errorElement: <ErrorPage />
    },
    {
        path: 'mailouts/mass-actions/generate-sample-letters',
        element: <GenerateSampleLettersPage />,
        errorElement: <ErrorPage />
    },

    {
        path: 'mailouts/work-order-create',
        element: <WorkOrderSetupPage />,
        errorElement: <ErrorPage />
    },

    // Work Orders
    {
        path: 'mailouts/work-orders',
        element: <WorkOrderLayout />,
        errorElement: <ErrorPage />,
        children: [
            {
                index: true,
                element: <WorkOrderListPage />,
                errorElement: <ErrorPage />
            },
            // Work Order Template Pages
            {
                path: ':id',
                element: <WorkOrderTemplateLayout />,
                errorElement: <ErrorPage />,
                children: [
                    {
                        index: true,
                        element: <WorkOrderTemplateEditPage />,
                        errorElement: <ErrorPage />
                    },
                    {
                        path: 'files',
                        element: <WorkOrderFileListPage />,
                        errorElement: <ErrorPage />
                    },
                    {
                        path: 'files/new',
                        element: <WorkOrderFileEditPage />,
                        errorElement: <ErrorPage />
                    },
                    {
                        path: 'files/:id2',
                        element: <WorkOrderFileEditPage />,
                        errorElement: <ErrorPage />
                    },

                    {
                        path: 'event-history',
                        element: <WorkOrderRunHistoryPage />,
                        errorElement: <ErrorPage />
                    },
                    {
                        path: 'generate-massmail',
                        element: <WorkOrderGenerateMassmailPage />,
                        errorElement: <ErrorPage />
                    },
                    {
                        path: 'event-history/:workOrderEventId',
                        element: <WorkOrderEventDetailsPage />,
                        errorElement: <ErrorPage />
                    },

                    {
                        path: 'event-history/:workOrderEventId/subjurisdiction-tax-table',
                        element: <WorkOrderEventSubjurisdictionTaxTablePage />,
                        errorElement: <ErrorPage />
                    },
                    {
                        path: 'event-history/:workOrderEventId/property-accounts-table',
                        element: <WorkOrderEventPropertyAccountsTablePage />,
                        errorElement: <ErrorPage />
                    }
                ]
            }
        ]
    }
];
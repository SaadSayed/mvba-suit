import { createRoot } from 'react-dom/client';
import './stylesheets/main.scss';
import { RouterProvider, createBrowserRouter } from 'react-router-dom';
import { mailoutRoutes } from './pages/Mailouts/routes';
import ErrorPage from './pages/error/ErrorPage';
import { bankruptcyRoutes } from './pages/Bankruptcy/routes';
import AppLayout from './app/AppLayout';
import { referenceRoutes } from './pages/reference/routes';
import { accountRoutes } from './pages/Accounts/routes';
import { reportRoutes } from './pages/Reports/routes';
import { staticSettingsRoutes } from './pages/Settings/routes';
import { suitRoutes } from './pages/Suits/routes';
import { batchRoutes } from './pages/Batches/routes';
import { workingSetRoutes } from './pages/WorkingSets/routes';
import { notificationRoutes } from './pages/Notifications/routes';

const mode = import.meta.env.MODE;
const isDev = import.meta.env.DEV;
console.log('Mode: ', mode);
console.log('isDev: ', isDev);

/**
 * Dynamically load the correct MSW setup based on environment.
 * - vite dev → uses ./mocks/browser (no Storybook dependencies)
 * - storybook → uses ./mocks/browser.storybook (msw-storybook-addon)
 */
async function enableMocking() {
  /**
   * 
   * 
     if (isDev) {
    console.log('🧩 Enabling MSW for development');
    const { worker } = await import('./mocks/browser');
    return worker.start({ onUnhandledRequest: 'bypass' });
  }
   */


  if (mode === 'storybook') {
    console.log('📖 Enabling MSW for Storybook');
    const { worker } = await import('./mocks/browser.storybook');
    // Storybook's msw addon already initializes, so this is just a stub
    return worker.start?.();
  }

  console.log('🚫 MSW disabled in production');
  return;
}

const router = createBrowserRouter([
  {
    path: "/",
    element: <AppLayout />,
    errorElement: <ErrorPage />,
    children: [
      ...mailoutRoutes,
      ...bankruptcyRoutes,
      ...referenceRoutes,
      ...accountRoutes,
      ...staticSettingsRoutes,
      ...reportRoutes,
      ...suitRoutes,
      ...batchRoutes,
      ...workingSetRoutes,
      ...notificationRoutes,
      { path: "error", element: <ErrorPage /> },
      { path: "*", element: <ErrorPage type="not-found" /> },
    ],
  },
],
    { basename: '/UI' }
);

async function bootstrapApp() {
    await enableMocking();
    console.log('Setting up the app');
    const rootElement = document.getElementById('root');
    if (!rootElement) throw new Error('Failed to find the root element');
    const root = createRoot(rootElement);
    root.render(<RouterProvider router={router} />);
}
bootstrapApp();

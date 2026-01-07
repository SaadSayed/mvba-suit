import Menu from '../components/layout/Menu';
import Page from '../components/layout/Page';
import AppSideMenu from '../components/layout/AppSideMenu';
import SideNav from '../components/layout/SideNav/SideNav';
import Debug from 'debug';
import { ThemeProvider } from '../contexts/themeContext';
import { useLocation, useNavigate } from 'react-router-dom';
const log = Debug('RouterIdentity');
import { ToastContainer } from 'react-toastify';
import { useContext, useEffect } from 'react';
import { UNSAFE_RouteContext } from 'react-router-dom';
import { useStore } from './stores/store';
import { setupResponseInterceptors } from './api/configuration/setupResponseInterceptor';
import GlobalConfirm from '../components/GlobalConfirm';
import { observer } from 'mobx-react-lite';
import { userSettingsStore, useUserSettingsStore } from './stores/userSettings/store';

const isDev = import.meta.env.DEV;
const mode = import.meta.env.MODE;

interface DebugRouterIdentityProps {
    sideMenuDimensions?: { width: number; height: number; top: number };
    windowDimensions?: { width: number; height: number };
    contentDimensions?: { width: number; height: number };
}

function DebugRouterIdentity(props: DebugRouterIdentityProps) {
    const ctx = useContext(UNSAFE_RouteContext);
    const loc = useLocation();
    if (isDev || mode === 'development') {
        return (
            <div
                style={{
                    position: 'fixed',
                    bottom: 0,
                    left: 0,
                    backgroundColor: 'rgba(0,0,0,0.7)',
                    color: 'white',
                    padding: '10px',
                    zIndex: 1000,
                    maxHeight: '40vh',
                    overflowY: 'auto',
                    fontSize: '12px'
                }}
            >
                <div>Router Debug Info:</div>
                <div>Key: {loc.key}</div>
                <div>Pathname: {loc.pathname}</div>
                <div>Search: {loc.search}</div>
                <div>Hash: {loc.hash}</div>
                <div>State: {JSON.stringify(loc.state)}</div>

                <br />
                <div>Layout Size Debug</div>
                <div>Side Menu: {JSON.stringify(props.sideMenuDimensions)}</div>
                <div>Window: {JSON.stringify(props.windowDimensions)}</div>
                <div>Content: {JSON.stringify(props.contentDimensions)}</div>
                <div>Window width minu sideMenu:</div>
                <div>
                    {props.windowDimensions?.width! -
                        props.sideMenuDimensions?.width! -
                        79}
                </div>
            </div>
        );
    }
    return null;
}

const AppLayout = () => {
    const navigate = useNavigate();
    const { layoutStore, userStore } = useStore();
    const { settingsStore } = useUserSettingsStore();
    userStore.setupUserStore();

    useEffect(() => {
        log('App is loaded');
        setupResponseInterceptors(navigate);

        if (userStore.userSettings.loginName) {
            settingsStore.setListId(userStore.userSettings.loginName);
            log("user Name: ", userStore.userSettings.loginName);
            // Load user settings based on the logged-in user's login name
            settingsStore.loadSettings();
        }
    

    }, [userStore.userSettingsLoading]);

    return (
        <>
            <DebugRouterIdentity
                sideMenuDimensions={layoutStore.sideMenuDimensions}
                windowDimensions={layoutStore.windowDimensions}
                contentDimensions={layoutStore.contentDimensions}
            />
            <ThemeProvider>
                <GlobalConfirm />
                <ToastContainer />
                <Menu />
                <AppSideMenu />
                <Page>
                    {/** Outlet for nested routes exists in SideNav */}
                    <SideNav />
                </Page>
            </ThemeProvider>
        </>
    );
};
export default observer(AppLayout);

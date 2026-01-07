// preview.js
import '../src/stylesheets/main.scss';
import { initialize, mswLoader } from 'msw-storybook-addon';
import { withRouter } from 'storybook-addon-remix-react-router';
import GlobalConfirm from '../src/components/GlobalConfirm';
import { handlers } from '../src/mocks/handlers';
import { ThemeProvider } from '../src/contexts/themeContext';
import Page from '../src/components/layout/Page';
import { useStore } from '../src/app/stores/store';

// Initialize MSW
initialize({}, handlers);

export const parameters = {
    parameters: {
        controls: {
            matchers: {
                color: /(background|color)$/i,
                date: /Date$/
            }
        },
        reactRouter: {
            routePath: '/ui/'
        }
    },
    loaders: [mswLoader]
};

export const decorators = [
    withRouter,
    (Story) => {
        const { userStore } = useStore();
        userStore.setupUserStore();

        return (
            <ThemeProvider>
           <GlobalConfirm />
                    <Page>
                        <div
                            style={{
                                display: 'flex',
                                position: 'fixed',
                                width: '100vw',
                                height: '100vh',
                                minWidth: '1024px'
                            }}
                        >
                            <div
                                id="MENU_ID"
                                style={{
                                    //  justifyContent: 'center',
                                    display: 'grid',
                                    // justifyContent: 'flex-start',
                                    alignItems: 'flex-start',
                                    gridAutoRows: 'max-content',
                                    paddingRight: '8px',
                                    overflow: 'scroll',
                                    minWidth: '1024px',
                                    minHeight: '600px'
                                }}
                            >
                                <Story />
                            </div>
                        </div>
                    </Page>
           
            </ThemeProvider>
        );
    }
];
export const tags = ['autodocs'];
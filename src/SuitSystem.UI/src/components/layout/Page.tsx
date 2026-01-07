import { observer } from 'mobx-react-lite';
import { useStore } from '../../app/stores/store';
import { makeStyles, tokens, shorthands } from '@fluentui/react-components';
import TestIndicator from './TestIndicator';
import AppSideMenu, { APP_SIDE_MENU_WIDTH } from './AppSideMenu';

const useStyles = makeStyles({
    page: {
        position: 'fixed',
        left: APP_SIDE_MENU_WIDTH,
        top: '45px',
        width: '100%',
        height: '100%', 
        backgroundColor: tokens.colorNeutralBackground1
    }
});

const Page = ({ children }: { children: React.ReactNode }) => {
    const { systemStore } = useStore();
    const { settings } = systemStore;
    const styles = useStyles();
    return (
        <div className={styles.page}>
            {settings.IsTestServer && (
                <>
                    <TestIndicator />
                </>
            )}
            {children}
        </div>
    );
};
export default observer(Page);

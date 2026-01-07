import NavBarWrapper, { BrandImage } from './NavBarWrapper';
import SettingsMenu from './SettingsMenu';
import { makeStyles } from '@fluentui/react-components';
import NotificationBadge from './AsynNotifications/NotificationBadge';
import Breadcrumb from './Breadcrumb';
import SearchBar from './SearchBar';
import { useStore } from '../../../app/stores/store';
import { observer } from 'mobx-react-lite';
import TeachingGuide from '../../TeachingPopover';
import { useNavigate } from 'react-router-dom';
import { TeacheringPopoverIds } from '../../../app/stores/userSettings/constants';

const menuStyles = makeStyles({
    left: {
        float: 'left'
    },
    right: {
        float: 'right',
        overflow: 'auto',
        paddingRight: '10px'
    },
    leftMobile: {
        float: 'left',
        marginLeft: '45px'
    }
});

const Menu = () => {
    const styles = menuStyles();
    const { layoutStore } = useStore();
    const navigate = useNavigate();
    return (
        <NavBarWrapper>
            <div className={styles.left}>
                <div className={styles.left}>
                    <BrandImage />
                </div>
                <div className={styles.right}>
                    <Breadcrumb />
                </div>
            </div>

            <div
                className={styles.right}
                style={{ marginRight: layoutStore.scrollbarWidth }}
            >
                <div className={styles.left}>
                    <SearchBar />
                </div>

                <div className={styles.right}>
                    <TeachingGuide
                        popoverId={TeacheringPopoverIds.EnhancedSettings}
                        title="Introducing Enhanced Settings!"
                        body={<>Personalize your workspace. Easily customize your theme, text size, <b>data list preferences</b>, and <b>default layout views</b>.</>}
                        onLearnMore={() => navigate('/settings/accessibility')}
                    >
                        <SettingsMenu />
                    </TeachingGuide>
                </div>
                <div className={styles.right}>
                    <NotificationBadge />
                </div>
            </div>
        </NavBarWrapper>
    );
};
export default observer(Menu);

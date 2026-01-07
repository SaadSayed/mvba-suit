import {
    makeStyles,
    Drawer,
    mergeClasses,
    tokens
} from '@fluentui/react-components';
import React, { useEffect } from 'react';
import useWindowDimensions from '../../../hooks/useWindowDimensions';
import { useElementDimensions } from '../../../hooks/useElementDeimensions';
import { useStore } from '../../../app/stores/store';
import { observer } from 'mobx-react-lite';
import { Outlet, useLocation } from 'react-router-dom';
import Debug from 'debug';
import LHSMenu from './LHSMenu';
const log = Debug('components:layout:SideNav');

export const SIDE_NAV_WIDTH = 300;
export const BOTH_NAV_WIDTH = '700px';

export const MenuSpacer = () => <div style={{ height: '25px' }} />;

const useMenuListContainerStyles = makeStyles({
    container: {},
    drawer: {
        backgroundColor: tokens.colorNeutralBackground2,
        width: `${SIDE_NAV_WIDTH}px`
    },
    root: {
        display: 'flex',

        height: '100%'
    },
    content: {
        flex: '1 1 auto',
        display: 'flex',
        flexDirection: 'column',
        minWidth: 0, // ✅ allows flex child to shrink instead of overflow
        overflowY: 'scroll' /* Shows only the vertical scrollbar */,
        overflowX: 'hidden' // ✅ prevents spill right
        //   maxWidth: '100%', // ✅ constrain to flex area width
        //  width: '100%',
        // scrollbarGutter: 'stable'
    },

    scrollable: {
        overflow: 'auto'
    }
});

export type PageType = 'scrollable' | 'fixed';

const Menu = () => {
    const styles = useMenuListContainerStyles();
    const [isOpen, setIsOpen] = React.useState(true);
    const { layoutStore } = useStore();
    const { pathname } = useLocation();
    const [type, setType] = React.useState<'inline' | 'overlay'>('inline');

    const dimensions = useWindowDimensions();

    React.useEffect(() => {
        if (dimensions && dimensions.width < 768) {
            setIsOpen(false);
            setType('overlay');
        } else {
            setIsOpen(true);
            setType('inline');
        }
        layoutStore.setWindowDimensions({
            width: dimensions.width,
            height: dimensions.height
        });
    }, [dimensions]);

    // Reset the scroll postion when the route changes
    const scrollableRef = React.useRef<HTMLDivElement | null>(null);
    React.useEffect(() => {
        if (scrollableRef.current) {
            scrollableRef.current.scrollTop = 0;
        }
    }, [pathname]);

    const h = dimensions.height;

    const menuRef = React.useRef<HTMLDivElement>(null);
    const menuDimensions = useElementDimensions(menuRef);

    useEffect(() => {
        layoutStore.setSideMenuDimensions({
            height: menuDimensions.height,
            width: menuDimensions.width,
            top: menuDimensions.top
        });
    }, [menuDimensions]);

    return (
        <>
            <div className={styles.root}>
                <Drawer
                    type={type}
                    ref={menuRef}
                    separator
                    open={isOpen}
                    className={styles.drawer}
                    onOpenChange={(_, { open }) => setIsOpen(open)}
                >
                    <LHSMenu />
                </Drawer>
                <div
                    className={mergeClasses(styles.content, styles.scrollable)}
                    id={'MENU_ID'}
                    ref={scrollableRef}
                    style={{
                        // IMPORTANT! This width calculation is necessary to prevent horizontal scrollbars
                        // on the main content area.
                        maxWidth: layoutStore.contentDimensions.width
                    }}
                >
                    <Outlet />
                </div>
            </div>
        </>
    );
};
export default observer(Menu);

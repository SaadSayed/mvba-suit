import {
    DrawerBody,
    DrawerHeader,
    DrawerHeaderTitle,
    makeStyles
} from '@fluentui/react-components';
import { useEffect, useState } from 'react';
import { useLocation } from 'react-router-dom';
import { getMenuContextFromPath } from './utils';
import MenuContext, { MenuContextType } from './MenuContext';
import { capitalizeTitle } from '../../../../app/utilities/text/capitalizeTitle';
import { useStore } from '../../../../app/stores/store';
import { observer } from 'mobx-react-lite';

const useStyles = makeStyles({
    menuContainer: {
        height: '100%',
        display: 'flex',
        flexDirection: 'column',
        overflowY: 'auto'
    }
});

const LHSMenu = () => {
    const { layoutStore } = useStore();
    const classes = useStyles();
    const [pathContext, setPathContext] = useState<MenuContextType>('iMPACT');
    const location = useLocation();
    useEffect(() => {
        setPathContext(getMenuContextFromPath(location.pathname));
    }, [location.pathname]);

    const [menuEl, setMenuEl] = useState<HTMLDivElement | null>(null);

    useEffect(() => {
        if (!menuEl) return;

        const update = () => {
            const rect = menuEl.getBoundingClientRect();
            layoutStore.setMenuDimensions({
                width: Math.round(rect.width),
                height: Math.round(rect.height)
            });
        };

        update();

        const ro = new ResizeObserver(() => {
            // Batch via rAF to avoid layout thrash on rapid changes
            requestAnimationFrame(update);
        });
        ro.observe(menuEl);

        return () => {
            ro.disconnect();
        };
    }, [menuEl, layoutStore]);


    return (
        <div ref={setMenuEl} className={classes.menuContainer}>
            <DrawerHeader>
                <DrawerHeaderTitle>
                    {capitalizeTitle(pathContext)}
                </DrawerHeaderTitle>
            </DrawerHeader>
            <DrawerBody>
                <MenuContext context={pathContext} />
            </DrawerBody>
        </div>
    );
};
export default observer(LHSMenu);

import React from 'react';
import logo from '../../../images/logo.png';
import mini_logo from '../../../images/mini_logo.png';
import { makeStyles, shorthands, tokens } from '@fluentui/react-components';
import useWindowDimensions from '../../../hooks/useWindowDimensions';
import { Image } from '@fluentui/react-components';
import { useElementDimensions } from '../../../hooks/useElementDeimensions';
import { useStore } from '../../../app/stores/store';

export interface Props {
    children: React.ReactNode;
}

const useStyles = makeStyles({
    navBar: {
        zIndex: 1000,
        position: 'fixed',
        top: 0,
        left: 0,
        width: '100vw',
        gridColumn: '1/3',
        gridRow: '1/2',
        backgroundColor: tokens.colorNeutralBackground3,
        padding: '5px',
        margin: 0,

        '@media only screen and (max-width: 850px)': {
            order: 1
        },
        borderBottom: `1px solid ${tokens.colorNeutralStroke2}`,
    },
    navBarBrand: {},
    nav: {},
    image: {
        paddingLeft: '10px',
        paddingTop: '5px',
        paddingRight: '10px'
    }
});

export const BrandImage = () => {
    const styles = useStyles();

    return (
        <div className={styles.image}>
            <Image
                src={logo}
                sizes="tiny"
                alt="Integrated MVBA Property Account Collection Technology"
                height="25"
            />
        </div>
    );
};

const NavBarWrapper = ({ children }: Props) => {
    const { layoutStore } = useStore();
    const styles = useStyles();
    const headerRef = React.useRef<HTMLElement | null>(null);

    React.useEffect(() => {
        const el = headerRef.current;
        if (!el) return;

        const update = () => {
            const rect = el.getBoundingClientRect();
            layoutStore.setMenuDimensions({height: rect.height, width: rect.width});
        };

        update(); // initial
        const ro = new ResizeObserver(() => update());
        ro.observe(el);

        return () => ro.disconnect();
    }, [layoutStore]);

    return (
        <header ref={headerRef} className={styles.navBar}>
            {children}
        </header>
    );
};
export default NavBarWrapper;

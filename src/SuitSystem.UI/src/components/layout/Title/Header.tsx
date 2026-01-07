import { makeStyles, tokens } from '@fluentui/react-components';
import { useStore } from '../../../app/stores/store';
import { observer } from 'mobx-react-lite';
import { useEffect, useRef } from 'react';

interface HeaderProps {
    children?: React.ReactNode;
}
const useStyles = makeStyles({
    header: {
        position: 'sticky',
        top: 0,
        padding: '8px 16px',
        zIndex: 100,
        alignSelf: 'stretch', // key: tells flex child to match parent width
        width: 'auto', // remove forced 100vw expansion
        maxWidth: 'calc(100vw - 340px)',
        backgroundColor: tokens.colorNeutralBackground2,
        borderBottom: `1px solid ${tokens.colorNeutralStroke1}`,
        boxShadow: '0 2px 4px rgba(0,0,0,0.05)'
    }
});

const Header = (props: HeaderProps) => {
    const { layoutStore } = useStore();
    const styles = useStyles();
    const headerRef = useRef<HTMLDivElement | null>(null);

    useEffect(() => {
        const el = headerRef.current;
        if (!el) return;

        const measure = () => {
            const rect = el.getBoundingClientRect();
            layoutStore.setTitleHeaderDimensions({ height: rect.height });
        };

        const ro = new ResizeObserver(measure);
        ro.observe(el);
        measure();

        return () => {
            ro.unobserve(el);
            ro.disconnect();
        };
    }, [layoutStore]);

    return (
        <div
            ref={headerRef}
            style={{ maxWidth: layoutStore.contentDimensions.width }}
            className={styles.header}
        >
            {props.children}
        </div>
    );
};
export default observer(Header);

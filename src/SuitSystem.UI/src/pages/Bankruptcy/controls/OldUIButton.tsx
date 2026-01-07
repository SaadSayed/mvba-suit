import { Button, Link, makeStyles, MenuButton } from '@fluentui/react-components';

import { useLocation, useParams } from "react-router-dom";
import { useStore } from '../../../app/stores/store';
import { observer } from 'mobx-react-lite';
import { NewButton } from '../../../components/Toolbar/Components/NewButton';

function mapCurrentLocationToAngular(
    pathname: string,
    id: string | undefined,
    id2: string | undefined,
    id3: string | undefined
): string {
    if (pathname.includes('property-accounts') && id3) {
        return `/#/bankruptcyPropertyAccount/${id}/${id2}/${id3}/edit`;
    } else if (pathname.includes('tracts') && id2) {
        return `/#/bankruptcyTract/${id}/${id2}/edit`
    } else if (pathname.includes('participants') && id2) {
        return `/#/participant/${id}/${id2}/edit`
    } else if (pathname.includes('claimants') && id2) {
        return `/#/claimant/${id}/${id2}/edit`
    } else if (pathname.includes('attorneys') && id2) {
        return `/#/bankruptcyAttorney/${id}/${id2}/edit`
    } else if (pathname.includes('files') && id) {
        return `/#/bankruptcyCase/${id}/uploadFiles`
    } else if (pathname.includes('history') && id) {
        return `/#/bankruptcyCaseHistory/${id}/edit`
    }
    return `/#/bankruptcy/${id}`;
}

const useStyles = makeStyles({
    text: {
        padding: '0px',
    
    }
});

const OldUIButton = () => {
    const { id, id2, id3 } = useParams();
    const { layoutStore } = useStore();
    const location = useLocation();
    const route = mapCurrentLocationToAngular(location.pathname, id, id2, id3);
    const text = layoutStore.screenSize !== 'medium' ? 'Old UI' : 'View in old UI';
    const styles = useStyles();
    return (
        <>
            <Button
                size={layoutStore.fontSize}
                appearance='subtle'
            >
                <Link
                className={styles.text}
                href={route}>{text}</Link>
            </Button>
        </>
    );
};
export default observer(OldUIButton);

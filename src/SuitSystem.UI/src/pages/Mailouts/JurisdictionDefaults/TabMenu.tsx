import { FormIcon, FormMultipleIcon } from '../../../components/icons';
import { RoutePath } from '../routes';
import { useParams } from "react-router-dom";
import { memo } from 'react';
import { useMailoutStyles } from '../styles';
import TabLinkList from '../../../components/layout/SideNav/Tab/TabLinkList';

export const TabMenu = memo(() => {
    const styles = useMailoutStyles();
    const { id } = useParams();
    const routeLetter = `${RoutePath.JurisdictionDefaults}/${id}/letters`;
    const routeJur = `${RoutePath.JurisdictionDefaults}/${id}`;

    const config = [
        {
            route: routeJur,
            name: 'Jurisdiction Default',
            icon: <FormIcon className={styles.jurisdictionIcon} />
        },
        {
            route: routeLetter,
            name: 'Jurisdiction Letter Defaults',
            icon: <FormMultipleIcon className={styles.jurisdictionIcon} />
        }
    ]

    return (
        <>
            <TabLinkList config={config} />
        </>
    );
});

import { useParams } from 'react-router-dom';
import { IJurisdictionDefault } from './interfaces';
import { useMailoutStore } from '../../../app/stores/mailoutStore';
import { useState, useEffect } from 'react';
import { RoutePath } from '../routes';
import { FormIcon, FormMultipleIcon } from '../../../components/icons';
import Title from '../../../components/layout/Title';
import { useMailoutStyles } from '../styles';

export interface IJurisdictionDefaultsTitleProps {
    title?: string;
    subtitle?: string;
    tabTitle?: string;
}

const JurisdictionDefaultsTitle = (props: IJurisdictionDefaultsTitleProps) => {
    const { id } = useParams();
    const { jurisdictionDefaultStore } = useMailoutStore();
    const styles = useMailoutStyles();
    const [jurisdiction, setJurisdiction] = useState<
        IJurisdictionDefault | undefined
    >();

    useEffect(() => {
        if (id) {
            const getDefaults = async () => {
                const jur =
                    await jurisdictionDefaultStore.getJurisdictionDefaultById(
                        id
                    );
                if (jur) {
                    setJurisdiction(jur);
                }
            };
            getDefaults();
        }
    }, [id]);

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
    ];

    return (
        <Title
            title={{
                text:   props.title ??' Jurisdiction Defaults',
                subtitle: props.subtitle ?? jurisdiction?.jurisdictionName ?? ''
            }}
            tabs={{ config, iconOnly: false }}
            layout={{
                faviconName: 'jurisdiction_default_favicon.png',
                tabTitle:
                   props.tabTitle ?? jurisdiction?.jurisdictionName ?? ''
            }}
        />
    );
};
export default JurisdictionDefaultsTitle;

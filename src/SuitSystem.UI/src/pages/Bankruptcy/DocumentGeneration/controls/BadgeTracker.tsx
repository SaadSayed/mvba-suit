import { Badge, Divider, makeStyles, tokens } from '@fluentui/react-components';
import { useLocation, useParams } from "react-router-dom";
import PageLink from '../../../../components/layout/SideNav/Menu/PageLink';

interface IOwnProps {
    name: string;
    step: number;
}

const useStyles = makeStyles({
    icon: {
        backgroundColor: tokens.colorPaletteGreenBorder2
    }
});

// Three locations
// 1. Select Documents
// 2. Provide Details
// 3. Select Claimants and Tracts

function getCurrentStepNumber(pathname: string, step: number) {
    if (pathname.includes('document-generation-completed')) {
        return 4;
    } else if (pathname.includes('step-3')) {
        return 3;
    } else if (pathname.includes('step-2')) {
        return 2;
    } else {
        return 1;
    }
}

function CurrentBadge({
    step,
    currentStep,
    name
}: {
    step: number;
    currentStep: number;
    name: string;
}) {
    const { id } = useParams();
    const styles = useStyles();
    if (step === currentStep) {
        return (
            <>
                {' '}
                <Badge appearance="filled"> {step}</Badge> {name}
            </>
        );
    } else if (step < currentStep) {
        return (
            <>
                <PageLink
                    to={`/bankruptcy/${id}/document-generation-step-${step}`}
                >
                    <Badge className={styles.icon} appearance="filled">
                        {' '}
                        &#x2713;
                    </Badge>{' '}
                    {name}
                </PageLink>
            </>
        );
    } else {
        return (
            <>
                <Badge appearance="filled" color="informative">
                    {step}
                </Badge>{' '}
                {name}
            </>
        );
    }
}

const BadgeTracker = (props: IOwnProps) => {
    const { pathname } = useLocation();

    const currentStep = getCurrentStepNumber(pathname, props.step);
    return (
        <>
            <Divider>
                <CurrentBadge
                    step={props.step}
                    currentStep={currentStep}
                    name={props.name}
                />
            </Divider>
        </>
    );
};
export default BadgeTracker;

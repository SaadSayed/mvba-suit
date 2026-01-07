import { Badge, Divider, makeStyles, tokens } from '@fluentui/react-components';
import BadgeTracker from './BadgeTracker';

export const useThreeColumnLayout = makeStyles({
    container: {},
    column: {
        width: '33.3333%',
        float: 'left'
    }
});

const ProgressTracker = () => {
    const classes = useThreeColumnLayout();
    return (
        <>
            <div className={classes.container}>
                <div className={classes.column}>
                    <Divider>
                        <BadgeTracker name="Select Documents" step={1} />
                    </Divider>
                </div>
                <div className={classes.column}>
                    <Divider>
                        <BadgeTracker name="Provide Details" step={2} />
                    </Divider>
                </div>
                <div className={classes.column}>
                    <Divider>
                        <BadgeTracker
                            name="Select Claimants and Tracts"
                            step={3}
                        />
                    </Divider>
                </div>
            </div>
        </>
    );
};
export default ProgressTracker;

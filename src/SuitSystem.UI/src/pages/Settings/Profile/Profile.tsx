import {
    Avatar,
    Button,
    Card,
    CardFooter,
    CardHeader,
    Link,
    Text
} from '@fluentui/react-components';
import { cardPanelStyles } from '../../../components/CasePanel/CardPanel';
import { useStore } from '../../../app/stores/store';
import { OpenIcon } from '../../../components/icons';
import { observer } from 'mobx-react-lite';

const Profile = () => {
    const { userStore, layoutStore } = useStore();
    const { userSettings, actualUserPermissions } = userStore;
    const styles = cardPanelStyles();

    const width = layoutStore.fullCarddWidth;
    return (
        <>
            <Card className={styles.card} style={{ width }}>
                <CardHeader
                    header={
                        <Text weight="semibold">
                            {userSettings?.userDisplayName ??
                                userSettings?.loginName}
                        </Text>
                    }
                    description={
                        <>
                            <Avatar
                                aria-label={userSettings?.userDisplayName}
                                name={userSettings?.userDisplayName}
                            />
                        </>
                    }
                />
                {actualUserPermissions?.isAdmin && (
                    <>
                        <Link href={`/#/user/${userSettings?.userId}/edit`}>
                            <Button icon={<OpenIcon />} iconPosition="after">
                                Manage
                            </Button>
                        </Link>
                    </>
                )}

                <br />
                <CardFooter>McCreary, Veselka, Bragg & Allen, P.C.</CardFooter>
            </Card>
        </>
    );
};
export default observer(Profile);

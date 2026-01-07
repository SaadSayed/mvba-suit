import { Button, makeStyles } from '@fluentui/react-components';
import { useStore } from '../../../app/stores/store';
import { EffectivePermissionTypes } from '../../../app/stores/userStore/interfaces';
import { CheckboxCheckedIcon, CheckboxUncheckedIcon } from '../../../components/icons';


export const permissionButtonStyles = makeStyles({
    wrapper: {
        columnGap: "15px",
        display: "flex",
        minWidth: "min-content",
    },
    button: {

    }
 });

const PermissionButton = ({
    effectivePermission,
    actualPermission,
    permissionType,
    text
}: {
    effectivePermission: boolean;
    actualPermission: boolean;
    permissionType: EffectivePermissionTypes,
    text: string
}) => {
    const { userStore } = useStore();
    const { changeUserPermissions } = userStore;
    const styles = permissionButtonStyles();
    
    return (
        <>
            {actualPermission && (
                <div className={styles.wrapper}>
           <Button
                    className={styles.button}
                    id="changeCanChangeBankruptcies"
                    onClick={() =>
                        changeUserPermissions(
                            permissionType
                        )
                    }
                    appearance="transparent"
                    icon={
                        effectivePermission ? (
                            <CheckboxCheckedIcon />
                        ) : (
                            <CheckboxUncheckedIcon />
                        )
                    }
                >
                   {text}
                </Button>
                </div>
     
            )}
        </>
    );
};
export default PermissionButton;

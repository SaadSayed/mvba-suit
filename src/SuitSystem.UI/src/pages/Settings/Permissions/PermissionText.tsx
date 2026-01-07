import { Text } from '@fluentui/react-components';

const PermissionText = ({
    actualPermission,
    permissionText
}: {
    actualPermission: boolean;
    permissionText: string;
}) => {
    if (actualPermission) {
        return <Text>{permissionText}</Text>;
    }
    return <></>;
};
export default PermissionText;

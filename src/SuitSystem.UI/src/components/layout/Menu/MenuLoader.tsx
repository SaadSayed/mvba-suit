import { MenuItem, Skeleton, SkeletonItem } from '@fluentui/react-components';

const MenuLoader = () => {
    return (
        <MenuItem>
            <Skeleton>
                <SkeletonItem />
            </Skeleton>
        </MenuItem>
    );
};
export default MenuLoader;

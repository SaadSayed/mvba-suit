import { SkeletonItem } from "@fluentui/react-components";
import { useStore } from "../../../../app/stores/store";
import { getSkeletonSize } from "./utilts";

function getLineHeight(size: 'small' | 'medium' | 'large') {
    switch (size) {
        case 'small':
            return 20;
        case 'medium':
            return 22;
        case 'large':
            return 24;
        default:
            return 18;
    }
}

export const Loader = ({ width }: { width: number }) => {
    const { layoutStore } = useStore();
    const skeletonSize = getSkeletonSize(layoutStore.fontSize);
    return (
        <div style={{ width: `${width}px`,
            height: `${getLineHeight(layoutStore.fontSize)}px`
        }}>
            <SkeletonItem size={skeletonSize} />
        </div>
    );
};

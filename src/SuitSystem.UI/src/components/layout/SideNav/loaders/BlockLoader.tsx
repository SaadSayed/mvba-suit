import { SkeletonItem } from "@fluentui/react-components";
import { useStore } from "../../../../app/stores/store";
import { getSkeletonSize } from "./utilts";

export const BlockLoader = ({
    width,
    lines
}: {
    width: number;
    lines: number;
}) => {
    const { layoutStore } = useStore();
    const skeletonSize = getSkeletonSize(layoutStore.fontSize);
    const lineArray = Array.from({ length: lines }, (_, i) => i);
    return (
        <div style={{ padding: '6px', width: `${width}px` }}>
            {lineArray.map((line) => (
                <div key={line} style={{ marginBottom: '6px' }}>
                    <SkeletonItem size={skeletonSize} />
                </div>
            ))}
        </div>
    );
};

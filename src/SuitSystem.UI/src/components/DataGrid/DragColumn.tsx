import {
    TableColumnDefinition,
    ToolbarButton
} from '@fluentui/react-components';
import { useDraggeableStyles } from './styles';
import { DragOverlay } from '@dnd-kit/core';
import { ReOrderDotsVertical } from '../icons';

interface IDragColumnProps<Type> {
    overlayWidth?: number;
    columns: TableColumnDefinition<Type>[];
    activeColId: string | null;
}
/**
 * Drag column overlay shown when dragging a column header
 * Uses the https://docs.dndkit.com/api-documentation/draggable/drag-overlay
 */
const DragColumn = <Type,>(props: IDragColumnProps<Type>) => {
    const draggableStyles = useDraggeableStyles();
    return (
        <DragOverlay>
            {props.activeColId ? (
                <div
                    className={draggableStyles.dragOverlayColumn}
                    style={{
                        width: props.overlayWidth ?? 'auto',
                        gap: 6
                    }}
                >
                    <span style={{ width: 16, textAlign: 'center' }}>
                        <ToolbarButton icon={<ReOrderDotsVertical />} />
                    </span>
                    <span
                        style={{
                            minWidth: 0,
                            overflow: 'hidden',
                            textOverflow: 'ellipsis',
                            whiteSpace: 'nowrap'
                        }}
                    >
                        {props.columns
                            .find((c) => c.columnId === props.activeColId)
                            ?.renderHeaderCell()}
                    </span>
                </div>
            ) : null}
        </DragOverlay>
    );
};
export default DragColumn;

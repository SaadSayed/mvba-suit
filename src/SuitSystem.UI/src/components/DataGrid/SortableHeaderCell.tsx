import React from 'react';
import { useSortable } from '@dnd-kit/sortable';
import { ToolbarButton } from '@fluentui/react-components';
import { ReOrderDotsVertical } from '../icons';

interface Props {
    columnId: string;
    children: React.ReactNode;
    disableDrag?: boolean;
    active?: boolean;
    onKeyboardMove?: (dir: 'left' | 'right') => void;
}

const HANDLE_W = 16;

const SortableHeaderCell: React.FC<Props> = ({
    columnId,
    children,
    disableDrag,
    active,
    onKeyboardMove
}) => {
    const { setNodeRef, listeners, attributes } = useSortable({
        id: columnId,
        disabled: !!disableDrag
    });

    return (
        <span
            style={{
                display: 'inline-flex',
                alignItems: 'center',
                minWidth: 0,
                gap: 6,
                opacity: active ? 0.6 : 1,
                transition: 'opacity 120ms'
            }}
        >
            {/* invisible drop target covering the cell bounds; zero layout impact */}
            <span
                ref={setNodeRef}
                style={{
                    position: 'absolute',
                    inset: 0,
                    pointerEvents: 'none'
                }}
                aria-hidden
            />
            {!disableDrag && (
                <span
                    {...listeners}
                    {...attributes}
                    onClick={(e) => e.stopPropagation()} // keep sort click working
                    title="Drag to reorder"
                    style={{
                        flex: '0 0 auto',
                        width: HANDLE_W,
                        height: 18,
                        display: 'inline-flex',
                        alignItems: 'center',
                        justifyContent: 'center',
                        cursor: 'grab',
                        userSelect: 'none',
                        color: 'var(--colorNeutralForeground3)'
                    }}
                >
                    <ToolbarButton
                        aria-label={`Reorder ${columnId}`}
                        icon={<ReOrderDotsVertical />}
                        onKeyDown={(e) => {
                            if (e.key === 'ArrowRight' || e.key === 'ArrowLeft') {
                                e.preventDefault();
                                e.stopPropagation();
                                onKeyboardMove?.(e.key === 'ArrowRight' ? 'right' : 'left');
                            }
                        }}
                    />
                </span>
            )}
            <span
                style={{
                    minWidth: 0,
                    overflow: 'hidden',
                    textOverflow: 'ellipsis',
                    whiteSpace: 'nowrap'
                }}
            >
                {children}
            </span>
        </span>
    );
};

export default SortableHeaderCell;

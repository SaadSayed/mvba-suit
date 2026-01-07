import React, { useEffect, useLayoutEffect, useRef, useState } from 'react';
import { Checkbox, TableRowId } from '@fluentui/react-components';
import CardLoader from '../../Loaders/pageTypes/CardLoader';
import { useStore } from '../../../app/stores/store';
import { useLocation } from 'react-router-dom';
import { useGridRowStyles } from '../styles';

export interface ICardViewProps<T extends { id: string }> {
    items: T[];
    cardTemplate: (
        item: T,
        onSelect?: (id: TableRowId) => void,
        isSelected?: boolean
    ) => JSX.Element;
    handleSelections?: (ids: TableRowId[]) => void;
    selections?: TableRowId[];
    isLoading?: boolean;
    autoResize?: boolean;
}

// 1) Implement as a generic function component (no memo yet)
function CardViewImpl<T extends { id: string }>(
    props: ICardViewProps<T>
): JSX.Element {
    const {
        items,
        cardTemplate,
        handleSelections,
        selections,
        isLoading,
        autoResize
    } = props;

    const { layoutStore } = useStore();
    const styles = useGridRowStyles();
    const location = useLocation();

    const [checked, setChecked] = useState(false);
    const cardRefs = useRef<Map<string, HTMLDivElement>>(new Map());
    const [uniformWidth, setUniformWidth] = useState<number | null>(null);
    const [uniformHeight, setUniformHeight] = useState<number | null>(null);
    const containerRef = useRef<HTMLDivElement | null>(null);
    const [measureKey, setMeasureKey] = useState(0);

    // Reset “Select All” when route changes
    useEffect(() => {
        setChecked(false);
    }, [location.pathname]);

    const onSelect = (id: TableRowId) => {
        if (!handleSelections || !selections) return;
        if (selections.includes(id)) {
            handleSelections(selections.filter((i) => i !== id));
        } else {
            handleSelections([...selections, id]);
        }
    };

    const handleSelectAll = () => {
        if (!handleSelections) return;
        const newChecked = !checked;
        setChecked(newChecked);
        handleSelections(newChecked ? items.map((i) => i.id) : []);
    };

    // Measure all rendered cards and compute the max width/height
    // Pass 1: measure natural widths to determine max card width
    useLayoutEffect(() => {
        if (!items || items.length === 0) {
            setUniformWidth(null);
            setUniformHeight(null);
            return;
        }
        let maxW = 0;
        cardRefs.current.forEach((wrapper) => {
            if (!wrapper) return;
            const cardEl = wrapper.firstElementChild as HTMLElement | null;
            const target = cardEl ?? wrapper;
            const w = (target as HTMLElement).offsetWidth;
            maxW = Math.max(maxW, Math.ceil(w));
        });
        if (maxW > 0) setUniformWidth(maxW);
    }, [items, isLoading, measureKey]);

    // Pass 2: after width is applied, measure heights to determine max card height
    useLayoutEffect(() => {
        if (props.autoResize) return;
        if (!uniformWidth) return;
        let maxH = 0;
        cardRefs.current.forEach((wrapper) => {
            if (!wrapper) return;
            const cardEl = wrapper.firstElementChild as HTMLElement | null;
            const target = cardEl ?? wrapper;
            const h = (target as HTMLElement).offsetHeight;
            maxH = Math.max(maxH, Math.ceil(h));
        });
        if (maxH > 0) setUniformHeight(maxH);
    }, [uniformWidth, items]);

    // Re-measure on container size changes (e.g., window resize)
    useEffect(() => {
        if (props.autoResize) return;
        const el = containerRef.current;
        if (!el || typeof ResizeObserver === 'undefined') {
            const onResize = () => setMeasureKey((k) => k + 1);
            window.addEventListener('resize', onResize);
            return () => window.removeEventListener('resize', onResize);
        }
        const ro = new ResizeObserver(() => setMeasureKey((k) => k + 1));
        ro.observe(el);
        return () => ro.disconnect();
    }, []);

    return (
        <>
            {handleSelections && (
                <Checkbox
                    label="Select All"
                    onChange={handleSelectAll}
                    checked={checked}
                />
            )}

            {/* key on container to force remount when route changes */}
            <div
                key={location.pathname}
                className={autoResize ? '' : styles.fullScreen}
                style={{
                    display: 'flex',
                    flexWrap: 'wrap',
                    alignContent: 'flex-start',
                    gap: '8px',
                    padding: autoResize ? undefined : '8px',
                    overflowX: 'hidden',
                    width: layoutStore?.contentDimensions?.width ?? '100%'
                }}
                ref={containerRef}
            >
                {isLoading ? (
                    <CardLoader />
                ) : (
                    items.map((item) => {
                        const element = cardTemplate(
                            item,
                            () => onSelect(item.id),
                            selections?.includes(item.id)
                        );
                        const styleForWrapper = uniformWidth
                            ? {
                                  width: uniformWidth,
                                  height: uniformHeight ?? undefined,
                                  flex: `0 0 ${uniformWidth}px`,
                                  display: 'flex'
                              }
                            : {};

                        const sizedElement =
                            uniformWidth && React.isValidElement(element)
                                ? React.cloneElement(
                                      element as React.ReactElement<any>,
                                      {
                                          style: {
                                              ...((element as any)?.props
                                                  ?.style ?? {}),
                                              width: '100%',
                                              height: uniformHeight
                                                  ? '100%'
                                                  : undefined
                                          }
                                      }
                                  )
                                : element;

                        return (
                            <div
                                key={item.id}
                                ref={(el) => {
                                    if (!el) {
                                        cardRefs.current.delete(item.id);
                                        return;
                                    }
                                    cardRefs.current.set(item.id, el);
                                }}
                                style={{ ...styleForWrapper }}
                            >
                                {sizedElement}
                            </div>
                        );
                    })
                )}
            </div>
        </>
    );
}

// 2) Create a typed alias for the generic component signature
type CardViewComponent = <T extends { id: string }>(
    props: ICardViewProps<T>
) => JSX.Element;

// 3) Memoize while preserving the generic call signature
const CardView = React.memo(CardViewImpl) as CardViewComponent;

export default CardView;

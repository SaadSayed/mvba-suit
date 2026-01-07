import React, { useEffect, useMemo, useRef, useState } from 'react';
import ReactMarkdown from 'react-markdown';
import { truncateString } from '../../../app/utilities/text/truncateString';
import PopoverComponent from '../../Popover';
import { findAndReplaceUrlsWithMarkdown } from '../../../app/utilities/text/findAndReplaceUrlsWithMarkdown';

export const DataGridTextArea = ({ text }: { text: string }) => {
    const processedText = useMemo(() => findAndReplaceUrlsWithMarkdown(text), [text]);
    const LEN = 400;
    const MAX_HEIGHT = 200;

    // Measure overflow with an offscreen probe that mirrors final styles
    const probeRef = useRef<HTMLDivElement | null>(null);
    const [isOverflowing, setIsOverflowing] = useState<boolean>(false);

    useEffect(() => {
        const measure = () => {
            const el = probeRef.current;
            if (!el) return;
            // scrollHeight includes full content height; compare to MAX_HEIGHT incl. paddings
            const overflowing = el.scrollHeight > MAX_HEIGHT;
            setIsOverflowing(overflowing);
        };

        // measure after mount/update
        measure();
        // remeasure on resize
        window.addEventListener('resize', measure);
        return () => window.removeEventListener('resize', measure);
    }, [processedText]);

    // Always render a hidden probe to determine overflow accurately with markdown + line breaks
    return (
        <div style={{ position: 'relative' }}>
            <div
                ref={probeRef}
                aria-hidden
                style={{
                    // mirror visible container styles
                    paddingTop: '10px',
                    paddingBottom: '10px',
                    whiteSpace: 'pre-line',
                    overflowWrap: 'anywhere',
                    maxHeight: `${MAX_HEIGHT}px`,
                    // make it not impact layout/scroll
                    position: 'absolute',
                    visibility: 'hidden',
                    pointerEvents: 'none',
                    zIndex: -1,
                    left: 0,
                    right: 0,
                }}
            >
                <ReactMarkdown>{processedText}</ReactMarkdown>
            </div>

            {!isOverflowing && (
                <div
                    style={{
                        paddingTop: '10px',
                        paddingBottom: '10px',
                        whiteSpace: 'pre-line',
                        overflowWrap: 'anywhere',
                        maxHeight: `${MAX_HEIGHT}px`,
                        overflowY: 'auto'
                    }}
                >
                    <ReactMarkdown>{processedText}</ReactMarkdown>
                </div>
            )}

            {isOverflowing && (
                <PopoverComponent
                    button={
                        <div
                            title="Click to view full text"
                            role="button"
                            aria-label="Content truncated. Click to view full text."
                            tabIndex={0}
                            onKeyDown={(e) => {
                                if (e.key === 'Enter' || e.key === ' ') {
                                    e.preventDefault();
                                    (e.currentTarget as HTMLElement).click();
                                }
                            }}
                            style={{
                                paddingTop: '10px',
                                paddingBottom: '10px',
                                whiteSpace: 'pre-line',
                                overflowWrap: 'anywhere',
                                maxHeight: `${MAX_HEIGHT}px`,
                                overflowY: 'hidden',
                                cursor: 'pointer',
                                transition:
                                    'background-color 0.2s ease, box-shadow 0.2s ease',
                                borderRadius: '4px',
                                position: 'relative'
                            }}
                        >
                            <ReactMarkdown>
                                {truncateString(processedText, LEN)}
                            </ReactMarkdown>
                            {/* Fade-out gradient to indicate more content */}
                            <div
                                aria-hidden
                                style={{
                                    position: 'absolute',
                                    left: 0,
                                    right: 0,
                                    bottom: 0,
                                    height: 28,
                                    pointerEvents: 'none',
                                    background:
                                        'linear-gradient(to bottom, rgba(255,255,255,0), rgba(255,255,255,1))'
                                }}
                            />
                            {/* Ellipsis badge as a visual affordance */}
                            <div
                                aria-hidden
                                style={{
                                    position: 'absolute',
                                    right: 8,
                                    bottom: 8,
                                    width: 20,
                                    height: 20,
                                    borderRadius: 9999,
                                    background: 'rgba(0,0,0,0.06)',
                                    color: '#666',
                                    display: 'flex',
                                    alignItems: 'center',
                                    justifyContent: 'center',
                                    fontSize: 12,
                                    fontWeight: 600,
                                    lineHeight: '20px',
                                    pointerEvents: 'none'
                                }}
                            >
                                …
                            </div>
                        </div>
                    }
                    content={
                        <div
                            style={{
                                paddingTop: '10px',
                                paddingBottom: '10px',
                                whiteSpace: 'pre-line',
                                overflowWrap: 'anywhere',
                            }}
                        >
                            <ReactMarkdown>{processedText}</ReactMarkdown>
                        </div>
                    }
                />
            )}
        </div>
    );
};

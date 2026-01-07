import React, { DetailedHTMLProps, HTMLAttributes, useEffect, useRef, useState } from 'react';
import { Element } from 'react-scroll';
import { useElementDimensions } from '../../hooks/useElementDeimensions';
import { CardPanel } from './CardPanel';

interface IOwnProps {
    title: string;
    action?: Pick<
        React.DetailedHTMLProps<
            React.HTMLAttributes<HTMLDivElement>,
            HTMLDivElement
        >,
        'key'
    >;
    children?: React.ReactNode;
    footer?: React.ReactNode;
    name?: string;
    positionCallBack: (position: string) => void;
    isFormPanel?: boolean;
    isCommentPanel?: boolean;
}

const CasePanel = ({
    title,
    action,
    children,
    footer,
    name = 'undefined',
    positionCallBack,
    isFormPanel = false,
    isCommentPanel = false
}: IOwnProps) => {
    const [intersection, setIntersection] = useState(false);
    const panelRef = useRef<HTMLDivElement>(null);
    const dimensions = useElementDimensions(panelRef);
    const [height, setHeight] = useState(150);

    const handlePositionChange = () => {
        if (!intersection && dimensions.top <= 150 && dimensions.top > 50) {
            positionCallBack(name);
            setIntersection(true);
        } else {
            setIntersection(false);
        }
    };
    useEffect(() => {
        handlePositionChange();
    }, [dimensions.top]);

    useEffect(() => {
        if (panelRef) {
            setHeight(panelRef?.current?.clientHeight ?? 150);
        }
      
      }, []); 

    return (
        <>
            <div ref={panelRef}
                style={{ minHeight: height}}
            >
                <Element name={name} id={name}>
                    <CardPanel 
                        title={title}
                        children={children}
                        action={action}
                        footer={footer}
                        isEditForm={isFormPanel}
                        isCommentPanel={isCommentPanel}
                    />
                </Element>
            </div>
        </>
    );
};
export default CasePanel;

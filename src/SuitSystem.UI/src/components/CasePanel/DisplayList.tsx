import { useState } from 'react';
import { DisplayText, IDisplayTextProps } from './DisplayText';
import { Button, Text } from '@fluentui/react-components';

export interface IDisplayListConfigOptions {
    size?: number;
    truncate?: boolean;
}

export interface IOwnProps extends IDisplayTextProps {
    list: string[];
    options?: IDisplayListConfigOptions;
}

const ShowMoreButton = ({ list, size, truncate, showAll, setShow }: { list: string[]; size: number, truncate: boolean, showAll: boolean, setShow: (b: boolean) => void }) => {
    if (list.length <= size && showAll === false) return <></>;
    if (truncate) {
        // count number of items beyond the size given to display.
        const hiddenItemsCount = list.length - size;
        if (hiddenItemsCount > 0) {
            return (
                <Text italic>Showing {size}  of {list.length} </Text>
            );
        }
    }
    return (
        <Button onClick={() => setShow(!showAll)}
            appearance='transparent'
            style={{
                maxWidth: '180px'
            }}
        >
            {showAll ? 'Show less' : `Show all ${list.length} items`}
        </Button>
    );
}

const DisplayList = (props: IOwnProps) => {
    const [ showAll, setShowAll ] = useState(false);
    const size = showAll ? props.list.length :props.options?.size || props.list.length;

    return (
        <>
            {props.list.map((item, index) => {
                if (index >= size) return <></>;
                return <DisplayText {...props} text={item} key={index} />;
            })}
            <ShowMoreButton list={props.list} size={size} truncate={props.options?.truncate ?? false} showAll={showAll} setShow={setShowAll} />
        </>
    );
};
export default DisplayList;

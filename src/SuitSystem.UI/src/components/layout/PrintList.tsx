import { useState } from 'react';
import { pageLinkStyles } from './SideNav/Menu/PageLink';
import { Body1, Body1Strong, Text } from '@fluentui/react-components';
import { truncateString } from '../../app/utilities/text/truncateString';
import { truncate } from 'fs';

interface PrintListProps {
    list: string[];
    bold?: boolean;
    maxLength?: number;
}
const PrintList = (props: PrintListProps) => {
    const { list, maxLength = 100 } = props;
    const [showFullList, setShowFullList] = useState(false);
    const styles = pageLinkStyles();

    const toggleShowFullList = () => {
        setShowFullList(!showFullList);
    };
    return (
        <>
            {props.bold ? (
                <Body1Strong>
                    {showFullList ? list.join(', ') : truncateString(list.join(', '), maxLength)}
                </Body1Strong>
            ) : (
                <Body1>
                    {showFullList ? list.join(', ') : truncateString(list.join(', '), maxLength)}
                </Body1>
            )}

            {(truncateString(list.join(', '), maxLength).length !== list.join(', ').length
            ) && (
                <>
                    <span onClick={toggleShowFullList} className={styles.link}>
                        {showFullList ? ' less' : ' more'}
                    </span>
                </>
            )}
          
        </>
    );
};
export default PrintList;

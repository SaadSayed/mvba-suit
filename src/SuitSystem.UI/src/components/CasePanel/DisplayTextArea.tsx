import { Link, Popover, PopoverSurface, PopoverTrigger, Text } from '@fluentui/react-components';
import { truncateString } from '../../app/utilities/text/truncateString';

export const DisplayTextArea = ({
    text,
    label,
    truncate = false,
    truncateLength = 100
}: {
    text?: string;
    label?: string;
    truncate?: boolean;
    truncateLength?: number;
}) => {
    if (!text) return <></>;
    const displayText = truncate ? truncateString(text, truncateLength) : text;

    const WithArrow = () => (
        <Popover withArrow>
          <PopoverTrigger disableButtonEnhancement>
            <Link>{displayText}</Link>
          </PopoverTrigger>
      
          <PopoverSurface tabIndex={-1}>
            <Text>{text}</Text>
          </PopoverSurface>
        </Popover>
      );


    return (
        <>
            {label ? (
                <>
                    {' '}
                    <Text weight="semibold">{label}</Text>
                  
                </>
            ) : (
                <></>
            )}
            {displayText.length !== text.length ? <WithArrow /> : <Text>{displayText}</Text>}
           
        </>
    );
};

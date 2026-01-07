import { Button } from "@fluentui/react-components";
import {
    bundleIcon,
    ArrowReset24Filled,
    ArrowReset24Regular,
  } from "@fluentui/react-icons";

export const ClearButton = ({ handleReset, idPrefix  }: { handleReset: () => void, idPrefix: string }) => {
    const Icon = bundleIcon(ArrowReset24Filled, ArrowReset24Regular);
    return (
        <>
            <Button
                size="small"
                appearance="subtle"
                data-testid="clear"
                id={`${idPrefix}ClearButton`}
                onClick={handleReset}
                tabIndex={-1}
                icon={<Icon />}
            >
                Clear
            </Button>
        </>
    );
};

import { useEffect } from 'react';
import { KeyboardKey } from './keyboardKey';
import Debug from 'debug';
const log = Debug('app:utilities:keyPress:useKeyPress');

export const useKeyPress = (
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    callback: (T?: any) => void,
    keys: KeyboardKey[],
    hasFocus = false,
    watchControlKey = false
) => {
    const onKeyDown = (event: KeyboardEvent) => {
        const wasAnyKeyPressed = keys.some((key) => event.key === key);
        if ((event.ctrlKey || event.metaKey) && wasAnyKeyPressed && hasFocus) {
            log(`Key pressed: ${event.key}`);
            event.preventDefault();
            callback();
        }

        if (
            wasAnyKeyPressed &&
            hasFocus && !watchControlKey
        ) {
            log(`Key pressed: ${event.key}`);
            event.preventDefault();
            callback();
        }
    };

    useEffect(() => {
        document.addEventListener('keydown', onKeyDown);

        return () => {
            document.removeEventListener('keydown', onKeyDown);
        };
    }, [onKeyDown]);
};

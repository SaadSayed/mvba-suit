import React from 'react';
import {
    FluentProvider,
    teamsLightTheme,
    webLightTheme
} from '@fluentui/react-components';
import { createDarkTheme, createLightTheme } from '@fluentui/react-components';

import type { BrandVariants, Theme } from '@fluentui/react-components';
import { use } from 'chai';
import { useStore } from '../app/stores/store';

export const brandColors: BrandVariants = {
    10: '#020304',
    20: '#12181F',
    30: '#1A2735',
    40: '#1F3347',
    50: '#25405A',
    60: '#2A4D6E',
    70: '#2F5A82',
    80: '#346897',
    90: '#3977AC',
    100: '#3F85C2',
    110: '#5393CF',
    120: '#6DA1D6',
    130: '#86AFDD',
    140: '#9CBDE3',
    150: '#B3CBE9',
    160: '#C8D9F0'
};
const smallFontSizes = {
    lineHeightBase100: '1rem',      // 16px
    lineHeightBase200: '1.125rem',  // 18px
    lineHeightBase300: '1.25rem',   // 20px
    lineHeightBase400: '1.375rem',  // 22px
    lineHeightBase500: '1.5rem',    // 24px
    fontSizeBase100: '0.625rem',    // 10px
    fontSizeBase200: '0.75rem',     // 12px
    fontSizeBase300: '0.875rem',    // 14px
    fontSizeBase400: '1rem',        // 16px
    fontSizeBase500: '1.125rem'     // 18px
};

const mediumFontSizes = {
    lineHeightBase100: '1.125rem', // 18px
    lineHeightBase200: '1.25rem',  // 20px
    lineHeightBase300: '1.375rem', // 22px
    lineHeightBase400: '1.5rem',   // 24px
    lineHeightBase500: '1.625rem', // 26px
    fontSizeBase100: '0.75rem',    // 12px
    fontSizeBase200: '0.875rem',   // 14px
    fontSizeBase300: '1rem',       // 16px
    fontSizeBase400: '1.125rem',   // 18px
    fontSizeBase500: '1.25rem'     // 20px
};

const largeFontSizes = {
    lineHeightBase100: '1.25rem',  // 20px
    lineHeightBase200: '1.375rem', // 22px
    lineHeightBase300: '1.5rem',   // 24px
    lineHeightBase400: '1.625rem', // 26px
    lineHeightBase500: '1.75rem',  // 28px
    fontSizeBase100: '0.875rem',   // 14px
    fontSizeBase200: '1rem',       // 16px
    fontSizeBase300: '1.125rem',   // 18px
    fontSizeBase400: '1.25rem',    // 20px
    fontSizeBase500: '1.375rem'    // 22px
};

export type ThemeFontSizes = 'small' | 'medium' | 'large'

export function createFontSizes(sizes: ThemeFontSizes) {
    switch (sizes) {
        case 'small':
            return smallFontSizes;
        case 'medium':
            return mediumFontSizes;
        case 'large':
            return largeFontSizes;
        default:
            return mediumFontSizes;
    }
}

export const lightTheme: Theme = {
    //...webLightTheme,
    ...createLightTheme(brandColors)
};

const darkTheme: Theme = {
    ...createDarkTheme(brandColors)
};

darkTheme.colorBrandForeground1 = brandColors[110]; // use brand[110] instead of brand[100]
darkTheme.colorBrandForeground2 = brandColors[120]; // use brand[120] instead of brand[110]

const initialState = {
    dark: false,
    toggleTheme: () => {},
    verticalFormAlignment: false,
    toggleFormAlgignment: () => {},
    fontSize: 'medium' as ThemeFontSizes,
    changeFontSize: (size: ThemeFontSizes) => {}
};

const ThemeContext = React.createContext(initialState);

function ThemeProvider({ children }: { children: React.ReactNode }) {
    const { layoutStore } = useStore();
    const [dark, setDark] = React.useState(false); // Default theme is light
    const [verticalFormAlignment, setVerticalFormAlignment] =
        React.useState(false);
    const [fontSizes, setFontSizes] = React.useState(mediumFontSizes);
    const [fontSize, setFontSize] = React.useState<ThemeFontSizes>('medium');

    // On mount, read the preferred theme
    React.useEffect(() => {
        const isDark = localStorage.getItem('dark') === 'true';
        const isVertical = localStorage.getItem('vertical') === 'true';
        const fontSize = localStorage.getItem('fontSize') as ThemeFontSizes;
        const fontTheme = createFontSizes(fontSize || 'medium');
        setFontSizes(fontTheme);
        layoutStore.setFontSizes(fontSize);
        setFontSize(fontSize || 'medium');
        setDark(isDark);
        setVerticalFormAlignment(isVertical);
    }, [dark, verticalFormAlignment]);

    const toggleTheme = () => {
        const isDark = !dark;
        localStorage.setItem('dark', JSON.stringify(isDark));
        setDark(isDark);
    };

    const toggleFormAlgignment = () => {
        const isVertical = !verticalFormAlignment;
        localStorage.setItem('vertical', JSON.stringify(isVertical));
        setVerticalFormAlignment(isVertical);
    };

    const changeFontSize = (size: ThemeFontSizes) => {
        const fontTheme = createFontSizes(size);
        localStorage.setItem('fontSize', size);
        setFontSizes(fontTheme);
        setFontSize(size);
        layoutStore.setFontSizes(size);
    };

    return (
        <ThemeContext.Provider
            value={{
                dark,
                toggleTheme,
                verticalFormAlignment,
                toggleFormAlgignment,
                fontSize,
                changeFontSize
            }}
        >
            <FluentProvider
                theme={dark ? darkTheme : { ...lightTheme, ...fontSizes }}
            >
                {children}
            </FluentProvider>
        </ThemeContext.Provider>
    );
}

export { ThemeProvider, ThemeContext };

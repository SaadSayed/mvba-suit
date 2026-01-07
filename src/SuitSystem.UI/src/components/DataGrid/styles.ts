import { makeStyles, tokens } from '@fluentui/react-components';

export const useGridRowStyles = makeStyles({
    fullScreen: {
        '@media screen and (max-width: 850px)': {
            width: '100vw'
        },
        width: `calc(100vw - 388px)`
    },
    rows: {
        ':hover': {
            backgroundColor: tokens.colorPaletteYellowBackground1,
            transition: 'background-color 150ms ease'
        },
        ':nth-child(even)': {
            backgroundColor: `color-mix(in srgb, ${tokens.colorPaletteRoyalBlueBackground2} 20%, transparent)`
        },
        ':nth-child(odd)': {
            backgroundColor: tokens.colorNeutralBackground2
        }
    },
    header: {}
});

export const useDraggeableStyles = makeStyles({
    dropIndicator: {
        position: 'absolute',

        top: 0,
        width: '4px',
        height: '100%',
        background: tokens.colorBrandBackground
    },
    dragOverlayColumn: {
        padding: '0 8px',
        display: 'flex',
        alignItems: 'center',

        fontWeight: 600,
        opacity: 0.8,
        background: tokens.colorNeutralBackground3,
        border: `1px solid ${tokens.colorNeutralStroke2}`,
        boxShadow: tokens.shadow4,

        cursor: 'copy',
        userSelect: 'none'
    }
});

export const useGridStyles = makeStyles({
    toolbarContainer: {
        marginTop: '8px',
        marginBottom: '8px',
        alignItems: 'flex-start',
        width: '100%'
    },
    paginationContainer: {
        paddingBottom: '16px'
    },
    toolbar: {
        justifyContent: 'space-between'
    },
    grid: {
        height: '100%',
        minHeight: '100%',

        '@media screen and (min-width: 1650px)': {
            maxWidth: '12000px',
            marginleft: 'auto',
            marginRight: 'auto'
        },
        '@media screen and (min-width: 1024px)': {
            // App Menu 40px. Side Nav 300px
            width: `calc(100vw - 380px)`,
            maxWidth: '1200px',
            marginleft: '8px',
            marginRight: 'auto'
        },
        '@media screen and (max-width: 850px)': {
            maxWidth: '900px',
            width: 'calc(100vw - 16px)'
        },
        maxWidth: '1200px',
        boxSizing: 'border-box',
        flex: '2',
        position: 'sticky'
        // background: 'lightblue'
    },
    rows: {
        ':nth-child(even)': {
            backgroundColor: tokens.colorNeutralBackground3
        }
    }
});

export const useGridToolbarStyles = makeStyles({
    toolbarContainer: {
        padding: '8px', // <-- Used in grid height caclucation.
        height: '40px', // <-- Used in grid height caclucation.
        // Total height  = 40px + 8px + 8px = 56px
        zIndex: 100,
        display: 'flex',
    },
    largeToolbarContainer: {
        padding: '8px', // <-- Used in grid height caclucation.
        height: '264px', // <-- Used in grid height caclucation.
        // Total height  = 40px + 8px + 8px = 56px
        zIndex: 100,
        display: 'flex',
    },
    gridContainer: {
      overflowX: 'hidden'
    }
});
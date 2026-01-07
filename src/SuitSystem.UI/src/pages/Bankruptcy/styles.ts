import { makeStyles, tokens } from "@fluentui/react-components";

export const useBankruptcyStyles = makeStyles({
    caseIcon: {
        color: tokens.colorBrandForeground1
    },
    comment: {
        color: tokens.colorPaletteGoldBorderActive
    },
    infoIcon: {
        color: tokens.colorBrandForeground1
    },
    searchHistory: {
        color: tokens.colorBrandForeground1,
        fontSize: '16px',
        position: 'relative',
        top: '2px',
        marginRight: '6px',
    },
    alert: {
        color: tokens.colorPaletteRedForeground1
    },
    created: {
        color: tokens.colorPaletteGreenForeground1
    }

})

import { makeStyles, tokens } from "@fluentui/react-components";

export const useStyles = makeStyles({
    selected: {
        backgroundColor: tokens.colorNeutralBackground1,
        width: '100%',
    },

    notSelected: {
        width: '100%',
        backgroundColor: tokens.colorNeutralBackground2,
    },
    menuNotSelected: {
        backgroundColor: tokens.colorNeutralBackground1,
        width: '100%',
    },
    link: {
        width: '100%',
        ':hover': {
            width: '100%',
            backgroundColor: tokens.colorNeutralBackground1Hover,
          },
    }
});
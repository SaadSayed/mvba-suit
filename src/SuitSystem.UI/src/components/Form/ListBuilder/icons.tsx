import { CheveronDoubleLeftIcon, CheveronDoubleRightIcon, CheveronLeftIcon, CheveronRightIcon } from "../../icons";

export const ICONS = {
    moveToAvailable: <CheveronLeftIcon />,
    moveAllToAvailable: [
        <CheveronDoubleLeftIcon />
    ],
    moveToSelected: <CheveronRightIcon />,
    moveAllToSelected: [
        <CheveronDoubleRightIcon />
    ],
    moveDown: <span className="fa fa-chevron-down" />,
    moveUp: <span className="fa fa-chevron-up" />,
    moveTop: <span className="fa fa-double-angle-up" />,
    moveBottom: <span className="fa fa-double-angle-down" />,
}
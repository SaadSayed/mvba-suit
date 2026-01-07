import { FluentIcon } from "@fluentui/react-icons";
import { ReactElement } from "react";

export interface ICommonToolbarProps {
        onClick?: () => void;
        tooltip?: string;
        isLoading?: boolean;
        disabled? : boolean;
        icon?: ReactElement<FluentIcon>;
}
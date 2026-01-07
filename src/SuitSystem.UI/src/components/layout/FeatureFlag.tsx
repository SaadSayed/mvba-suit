import { ReactNode } from "react";
import { isDeveloperEnabled } from "../../app/api/configuration/api";

const FeatureFlag = ({ children }: {children: ReactNode}) => {
    if (isDeveloperEnabled) {
    return <>
    {children}
    
    </>;
    } else {
        return <></>
    }
};
export default FeatureFlag;

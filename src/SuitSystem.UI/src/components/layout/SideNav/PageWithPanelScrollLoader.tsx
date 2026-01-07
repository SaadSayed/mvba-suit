import { CardPanel } from "../../CasePanel";
import { IPanelConfig } from "./PageWithPanelScroll";

export interface PageWithPanelScrollLoaderProps {
    panelConfig: IPanelConfig[];
}

const PageWithPanelScrollLoader = (props: PageWithPanelScrollLoaderProps) => {
    const { panelConfig } = props;

    return (
        <div>
            {panelConfig.map((item, index) => (
                <CardPanel key={index}
                    title={item.panelTitle ?? ''}
                >
                    {/* Render your loading skeleton or placeholder here */}
                    {item.loader ? item.loader : <></>}
                </CardPanel>
            ))}
        </div>
    );
};
export default PageWithPanelScrollLoader;
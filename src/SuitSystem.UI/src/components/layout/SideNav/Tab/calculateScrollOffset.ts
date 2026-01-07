import { ThemeFontSizes } from "../../../../contexts/themeContext";

export const SCROLL_OFFSET = -8;

export function calculateHeaderOffset(
    hasPageTitle: boolean,
    hasSubTitle: boolean,
    hasTabs: boolean,
    hasItemNav: boolean = false,
    fontSize: ThemeFontSizes = 'medium'
): number {
    /*
    * The following calculations are based on the default Fluent UI font sizes
    * which in impact is considered 'small'. If the font size is changed to
    * 'medium' or 'large' the offsets will need to be adjusted accordingly.
    */
   const fontSizeAdjustment = fontSize === 'small' ? 0 : fontSize === 'medium' ? 16 : 30;
   const itemNavAdjustment = fontSize === 'small' ? 0 : fontSize === 'medium' ? 3 : 6;
    // Title, SubTitle, Tabs, and ItemNav
    if (hasPageTitle && hasSubTitle && hasTabs && hasItemNav) {
        return 132 + fontSizeAdjustment+ itemNavAdjustment;
        // Title, SubTitle, and Tabs
    } else if (hasPageTitle && hasSubTitle && hasTabs) {
        return 101 + fontSizeAdjustment;
        // Title and SubTitle
    } else if (hasPageTitle && hasSubTitle && !hasTabs) {
        return 71 // No font size adjustment needed.
        // Title and Tabs
    } else if (hasPageTitle && !hasSubTitle && hasTabs) {
        return 91 + fontSizeAdjustment;
        // Title Only
    } else if (hasPageTitle && !hasSubTitle && !hasTabs) {
        return 47 
    }
    return 11;
}

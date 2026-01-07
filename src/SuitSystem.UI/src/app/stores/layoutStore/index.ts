import Debug from 'debug';
import { getVersion } from '../../api/system/getVersion';
import { makeAutoObservable } from 'mobx';
import { SCROLL_OFFSET } from '../../../components/layout/SideNav/Tab/calculateScrollOffset';
import { ThemeFontSizes } from '../../../contexts/themeContext';
const log = Debug('app:LayoutStore');

export function isMac() {
    return navigator.userAgent.toLowerCase().includes('mac');
}

export function isWindows() {
    return navigator.userAgent.toLowerCase().includes('win');
}

const APP_SIDE_MENU_WIDTH = 79;
const SCROLL_BAR_WIDTH = 17;

export default class LayoutStore {
    version = '';
    menuDimensions = {
        height: 0,
        width: 0
    };
    titleHeaderDimensions = {
        height: 0,
    };
    sideMenuDimensions = {
        height: 0,
        width: 300,
        top: 0
    };
    windowDimensions = {
        height: 0,
        width: 0
    };

    gridToolbarDimensions = {
        height: 0,
        width: 0,
        top: 0
    };
    isLoading = true;

    scrollbarWidth = window.innerWidth - document.documentElement.clientWidth;
    isWindows = true;
    fontSize: ThemeFontSizes = 'medium';

    constructor() {
        makeAutoObservable(this);
        this.loadVersion();
        this.calculateScrollbarWidth();
        this.isWindows = isWindows();
    }

    calculateScrollbarWidth() {
        // Create a temporary div element
        const scrollDiv = document.createElement('div');

        // Apply styles to force a scrollbar
        scrollDiv.style.width = '100px';
        scrollDiv.style.height = '100px';
        scrollDiv.style.overflow = 'scroll';
        scrollDiv.style.position = 'absolute';
        scrollDiv.style.top = '-9999px'; // Move it off-screen

        // Append the div to the body
        document.body.appendChild(scrollDiv);

        // Calculate the scrollbar width
        const scrollbarWidth = scrollDiv.offsetWidth - scrollDiv.clientWidth;

        // Remove the temporary div
        document.body.removeChild(scrollDiv);
        this.scrollbarWidth = scrollbarWidth;
    }

    setFontSizes = (size: ThemeFontSizes) => {
        this.fontSize = size;
    };

    get scrollToOffset() {
        const PADDING = 6;
        return -1 * (this.titleHeaderDimensions.height + PADDING);
    }

    get headerOffset() {
        // Top Menu height + Title height
        const TEMP_ADJUSTMENT = 450; // Temporary adjustment for padding/margin issues
        return this.titleHeaderDimensions.height + this.menuDimensions.height + TEMP_ADJUSTMENT;
    }

    get scrollOffset() {
        return SCROLL_OFFSET;
    }

    get contentDimensions() {
        const contentWidth =
            this.windowDimensions.width - this.sideMenuDimensions.width - APP_SIDE_MENU_WIDTH;

        return {
            height:
                this.windowDimensions.height -
                (this.titleHeaderDimensions.height +
                    this.menuDimensions.height),
            width: contentWidth
        };
    }

    get fullCarddWidth() {
        const PADDING = 16;
        return this.contentDimensions.width - PADDING;
    }

    get gridDimensions() {
        const contentWidth =
            this.windowDimensions.width - this.sideMenuDimensions.width - 80;

        return {
            height:
                this.windowDimensions.height -
                (this.titleHeaderDimensions.height +
                    this.menuDimensions.height +
                    this.gridToolbarDimensions.height),
            width: contentWidth
        };
    }

    get scrollPanelWidth() {
        const RHS_PANEL_WIDTH = 260;
        return this.contentDimensions.width - RHS_PANEL_WIDTH;
    }

    get screenSize() {
        if (this.windowDimensions.width < 1200) {
            return 'extra-small';
        } else if (this.windowDimensions.width < 1600) {
            return 'small';
        } else {
            return 'medium';
        }
    }

    loadVersion = async () => {
        try {
            const response = await getVersion();
            this.setVersion(response);
            this.isLoading = false;
        } catch (error) {
            log('Error loading version', error);
            return error;
        }
    };

    setTitleHeaderDimensions = ({height}: {height: number}) => {
        this.titleHeaderDimensions.height = height;
        // Don't use width here. That's managed by the window resize
    };
    setMenuDimensions = ({height, width}: {height: number, width: number}) => {
        console.log('Setting menu dimensions', height, width);
        this.menuDimensions = {
            height: height,
            width: width
        };
    };
    setWindowDimensions = ({height, width}: {height: number, width: number}) => {
        this.windowDimensions = {
            height: height,
            width: width
        };
    };
    setSideMenuDimensions = ({height, width, top}: {height: number, width: number, top: number}) => {
        this.sideMenuDimensions = {
            height: height,
            width: width,
            top: top
        };
    };

    setGridToolbarDimensions = (height: number, width: number, top: number) => {
        this.gridToolbarDimensions = {
            height: height,
            width: width,
            top: top
        };
    };

    private setVersion(version: string) {
        this.version = version;
    }
}

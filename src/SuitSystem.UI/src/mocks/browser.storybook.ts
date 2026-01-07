// src/mocks/browser.storybook.ts
import { initialize, mswDecorator } from 'msw-storybook-addon';
import { handlers } from './handlers';

// Initialize the MSW addon for Storybook
initialize();

export const worker = {
  start: () => Promise.resolve(),
};

export const decorators = [mswDecorator];

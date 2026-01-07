import { expect, beforeAll, afterEach, afterAll, vi } from 'vitest';
import '@testing-library/jest-dom/vitest';
import { cleanup } from '@testing-library/react';
import type { TestingLibraryMatchers } from '@testing-library/jest-dom/matchers';
import * as matchers from '@testing-library/jest-dom/matchers';
import { server } from './src/mocks/node';

// Consider using a library: https://www.npmjs.com/package/vitest-localstorage-mock
const localStorageMock = {
    getItem: vi.fn(),
    setItem: vi.fn(),
    clear: vi.fn(),
    removeItem: vi.fn(),
    length: 0, // Or implement a dynamic length
    key: vi.fn()
};
Object.defineProperty(global, 'localStorage', { value: localStorageMock });

declare module 'vitest' {
    interface Assertion<T = any>
        extends jest.Matchers<void, T>,
            TestingLibraryMatchers<T, void> {}
}

expect.extend(matchers);

beforeAll(() => server.listen());
server.events.on('request:start', ({ request }) => {
    console.log('MSW intercepted:', request.method, request.url);
});

afterEach(() => {
    server.resetHandlers();
    cleanup();
});
afterAll(() => server.close());

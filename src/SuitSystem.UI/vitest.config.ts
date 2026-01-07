import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    environment: 'jsdom',
    globals: true,
    setupFiles: ['setupTest.ts'],
    include: ['src/**/*.test.{ts,tsx}'],
  },
});

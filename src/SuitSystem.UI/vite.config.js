import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import checker from 'vite-plugin-checker';
import { visualizer } from 'rollup-plugin-visualizer';
import path from 'node:path';

// tiny virtual module to neutralize accidental storybook runtime imports
const EMPTY_VIRTUAL = '\0virtual:empty-storybook';

export default defineConfig(({ command }) => {
    const isTest = command === 'test';

    return {
        build: {
            chunkSizeWarningLimit: 700,
            manifest: true,
            outDir: 'build',
            sourcemap: false,
            commonjsOptions: { include: [/node_modules/] },
            rollupOptions: {
                output: {
                    chunkFileNames: 'static/js/[name].js',
                    entryFileNames: 'static/js/[name].js',
                    assetFileNames: ({ name }) => {
                        if (/\.(gif|jpe?g|png|svg)$/.test(name ?? ''))
                            return 'static/images/[name][extname]';
                        if (/\.css$/.test(name ?? ''))
                            return 'static/css/[name][extname]';
                        return 'static/[name][extname]';
                    }
                },
                // ✅ Predicate function (no globs!) to exclude Storybook and .stories files
                external: (id) =>
                    id.includes('.stories.') ||
                    id.includes('.storybook') ||
                    id.startsWith('@storybook/')
            }
        },

        define: { _global: {} },

        plugins: [
            react({ include: /\.(mdx|js|jsx|ts|tsx)$/ }),
            checker({ typescript: true }),
            visualizer(),

            // 👇 plugin that provides the empty module (only used by alias below)
            {
                name: 'virtual-empty-storybook',
                resolveId(id) {
                    if (id === EMPTY_VIRTUAL) return id;
                },
                load(id) {
                    if (id === EMPTY_VIRTUAL) {
                        // Export minimal no-ops so accidental calls don't crash your app
                        return `
              export const useArgs = () => { throw new Error('Storybook runtime is not available'); };
              export const useGlobals = () => { throw new Error('Storybook runtime is not available'); };
              export const useParameter = () => undefined;
              export default {};
            `;
                    }
                }
            }
        ],

        resolve: {
            dedupe: ['react', 'react-dom', 'react-router', 'react-router-dom'],
            alias: [
                  { find: '@', replacement: path.resolve(__dirname, 'src') },
                ...(isTest
                    ? []
                    : [
                          {
                              find: '@storybook/preview-api',
                              replacement: EMPTY_VIRTUAL
                          }
                      ])
            ]
        },

        optimizeDeps: {
            include: ['react', 'react-dom', 'react-router', 'react-router-dom'],
            exclude: [
                '@storybook/*',
                '@storybook/react',
                '@storybook/react-vite',
                '@storybook/preview-api',
                '@storybook/addon-interactions',
                '@storybook/addon-links',
                '@storybook/addon-docs',
                '@storybook/addon-coverage',
                '@chromatic-com/storybook',
                'storybook-addon-remix-react-router'
            ]
        },

        server: {
            // 🚫 Don’t watch or reload Storybook-related files during app dev
            watch: {
                ignored: [
                    '**/.storybook/**',
                    '**/*.stories.*',
                    '**/*.story.*',
                    '**/stories/**'
                ]
            }
        },
        ...(isTest
            ? {
                    test: {
                        globals: true,
                        environment: 'jsdom',
                        setupFiles: './setupTest.ts',
                        resolve: { alias: { '@storybook/jest': 'vitest' } }
                    }
                }
            : {}),
    };
});

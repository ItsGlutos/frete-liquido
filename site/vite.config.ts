import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';

const siteUrl = process.env.VITE_SITE_URL || 'https://frete-liquido.vercel.app/';

export default defineConfig(({ command }) => ({
  plugins: [
    react(),
    {
      name: 'site-url-tokens',
      transformIndexHtml(html) {
        return html.replaceAll('__SITE_URL__', siteUrl);
      }
    }
  ],
  base: command === 'serve' ? '/' : process.env.VITE_BASE || '/',
  build: {
    target: 'es2022',
    assetsInlineLimit: 2048
  },
  test: {
    environment: 'jsdom',
    setupFiles: ['./src/test/setup.ts'],
    css: false,
    restoreMocks: true,
    testTimeout: 15000,
    coverage: {
      provider: 'v8',
      reporter: ['text', 'html'],
      include: ['src/**/*.{ts,tsx}'],
      exclude: ['src/main.tsx', 'src/test/**', 'src/**/*.test.{ts,tsx}']
    }
  }
}));

import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';
import { PHOTO_SIZES } from './src/data/photo-sizes.ts';

const siteUrl = process.env.VITE_SITE_URL || 'https://frete-liquido.vercel.app/';

export default defineConfig(({ command }) => {
  const base = command === 'serve' ? '/' : process.env.VITE_BASE || '/';
  const basePrefix = base.endsWith('/') ? base : `${base}/`;

  return {
    plugins: [
      react(),
      {
        name: 'site-url-tokens',
        transformIndexHtml(html) {
          return html.replaceAll('__SITE_URL__', siteUrl);
        }
      },
      {
        name: 'hero-preload',
        transformIndexHtml: {
          order: 'post',
          handler(html, ctx) {
            if (!ctx.bundle) return html;

            const keys = Object.keys(ctx.bundle);
            const variant = (width: number) => {
              if (width === 1280) {
                return (
                  keys.find(
                    key =>
                      /^assets\/containers-[^/]+\.jpg$/.test(key) &&
                      !/^assets\/containers-(480|640|720|960)-/.test(key)
                  ) ?? null
                );
              }
              return (
                keys.find(key => new RegExp(`^assets/containers-${width}-[^/]+\\.jpg$`).test(key)) ??
                null
              );
            };

            const widths = [480, 640, 720, 960, 1280] as const;
            const variants = widths.map(width => ({ width, key: variant(width) }));
            if (variants.some(item => !item.key)) return html;

            const url = (key: string) => `${basePrefix}${key}`;
            const imagesrcset = variants
              .map(item => `${url(item.key!)} ${item.width}w`)
              .join(', ');
            const hero720 = variants.find(item => item.width === 720)!.key!;

            return {
              html,
              tags: [
                {
                  tag: 'link',
                  attrs: {
                    rel: 'preload',
                    as: 'image',
                    type: 'image/jpeg',
                    fetchpriority: 'high',
                    href: url(hero720),
                    imagesrcset,
                    imagesizes: PHOTO_SIZES.containers
                  },
                  injectTo: 'head'
                }
              ]
            };
          }
        }
      }
    ],
    base,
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
  };
});

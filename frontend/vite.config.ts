import tailwindcss from '@tailwindcss/vite';
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import { lingui } from '@lingui/vite-plugin';

export default defineConfig({
  plugins: [react(), tailwindcss(), lingui({ macroTransform: true })],
  resolve: {
    tsconfigPaths: true,
  },
});

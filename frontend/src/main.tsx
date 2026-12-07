import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { RouterProvider } from 'react-router';
import { router } from './router';
import './index.css';
import { activateLocale, detectLocale } from './i18n';
import { I18nProvider } from '@lingui/react';
import { i18n } from '@lingui/core';

activateLocale(detectLocale());

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <I18nProvider i18n={i18n}>
      <RouterProvider router={router} />
    </I18nProvider>
  </StrictMode>
);

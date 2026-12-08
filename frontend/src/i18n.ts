import { detect, fromStorage, fromUrl } from '@lingui/detect-locale';
import { messages as deMessages } from './locales/de';
import { messages as enMessages } from './locales/en';
import { i18n, type Messages } from '@lingui/core';

export type AppLocales = 'de' | 'en';
const DEFAULT_LOCALE: AppLocales = 'de';

export const LOCALES: Record<AppLocales, Messages> = {
  de: deMessages,
  en: enMessages,
};

export const detectLocale = () =>
  detect(fromUrl('lang'), fromStorage('lang'), DEFAULT_LOCALE);

export const setLocale = (locale: AppLocales) => {
  const messages = LOCALES[locale];
  i18n.loadAndActivate({ locale, messages });
};

export async function activateLocale(locale: string | null) {
  if (!locale || !LOCALES[locale as AppLocales]) {
    setLocale(DEFAULT_LOCALE);
  } else {
    setLocale(<AppLocales>locale);
  }
}

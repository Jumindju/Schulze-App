import { Trans, useLingui } from '@lingui/react/macro';
import { setLocale, type AppLocales } from '../i18n';

export const HomePage = () => {
  const { i18n } = useLingui();

  const changeLanguage = () => {
    const otherLocale: AppLocales = i18n.locale === 'de' ? 'en' : 'de';

    setLocale(otherLocale);
  };

  return (
    <div className="flex flex-col gap-4">
      <Trans>Example Message</Trans>

      <button
        onClick={changeLanguage}
        className="rounded-2xl bg-primary p-2 text-white"
      >
        <Trans>Change language</Trans>
      </button>
    </div>
  );
};

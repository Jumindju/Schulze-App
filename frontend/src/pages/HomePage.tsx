import { Trans, useLingui } from "@lingui/react/macro";
import { setLocale, type AppLocales } from "../i18n";
import { useAuth } from "@zitadel/react-auth";
import { Navigate } from "react-router-dom";

export const HomePage = () => {
  const { i18n } = useLingui();
  const auth = useAuth();

  if (auth.isLoading) {
    return <p>TODO: Home auth loading Loading...</p>;
  }

  if (auth.isAuthenticated) {
    return <Navigate to="/farm" replace />;
  }

  const changeLanguage = () => {
    const otherLocale: AppLocales = i18n.locale === "de" ? "en" : "de";

    setLocale(otherLocale);
  };

  return (
    <div className="flex flex-col gap-4">
      <Trans>Example Message</Trans>

      <button
        onClick={changeLanguage}
        className="rounded-2xl bg-primary-fixed p-2 text-white"
      >
        <Trans>Change language</Trans>
      </button>

      <button
        onClick={() => void auth.signinRedirect()}
        className="rounded-2xl bg-primary p-2 text-white"
      >
        <Trans>Login</Trans>
      </button>
    </div>
  );
};

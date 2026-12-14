import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { RouterProvider } from "react-router-dom";
import { router } from "./router";
import "./index.css";
import { activateLocale, detectLocale } from "./i18n";
import { I18nProvider } from "@lingui/react";
import { i18n } from "@lingui/core";
import { AuthProvider } from "@zitadel/react-auth";
import { ColorModeProvider } from "./providers/ColorModeProvider";

const { VITE_ZITADEL_AUTHORITY, VITE_ZITADEL_CLIENT_ID } = import.meta.env;

if (!VITE_ZITADEL_AUTHORITY || !VITE_ZITADEL_CLIENT_ID) {
  throw new Error("Missing Zitadel configuration");
}

const appUrl = window.location.origin;

activateLocale(detectLocale());

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <I18nProvider i18n={i18n}>
      <AuthProvider
        authority={VITE_ZITADEL_AUTHORITY}
        client_id={VITE_ZITADEL_CLIENT_ID}
        redirect_uri={`${appUrl}/auth/callback`}
        post_logout_redirect_uri={`${appUrl}/auth/logout/callback`}
        scope="openid profile email offline_access"
        onSigninCallback={() => {
          window.history.replaceState(
            {},
            document.title,
            window.location.pathname
          );
        }}
      >
        <ColorModeProvider>
          <RouterProvider router={router} />
        </ColorModeProvider>
      </AuthProvider>
    </I18nProvider>
  </StrictMode>
);

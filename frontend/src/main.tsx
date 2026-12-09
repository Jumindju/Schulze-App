import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { RouterProvider } from "react-router-dom";
import { router } from "./router";
import "./index.css";
import { activateLocale, detectLocale } from "./i18n";
import { I18nProvider } from "@lingui/react";
import { i18n } from "@lingui/core";
import { AuthProvider } from "@zitadel/react-auth";

activateLocale(detectLocale());

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <I18nProvider i18n={i18n}>
      <AuthProvider
        authority="http://localhost:5300/"
        client_id="403232503097262083"
        redirect_uri="http://localhost:5173/auth/callback"
        post_logout_redirect_uri="http://localhost:5173/auth/logout/callback"
        scope="openid profile email offline_access"
        onSigninCallback={() => {
          window.history.replaceState(
            {},
            document.title,
            window.location.pathname
          );
        }}
      >
        <RouterProvider router={router} />
      </AuthProvider>
    </I18nProvider>
  </StrictMode>
);

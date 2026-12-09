import { Trans } from "@lingui/react/macro";
import { useAuth } from "@zitadel/react-auth";
import { Link, Outlet } from "react-router-dom";

export const AuthenticatedLayout = () => {
  const auth = useAuth();

  if (auth.isLoading) {
    return <p>TODO: Loading...</p>;
  }

  if (!auth.isAuthenticated) {
    // void auth.signinRedirect();
    return <p>Redirecting to login…</p>;
  }

  return (
    <div>
      <header
        style={{
          display: "flex",
          justifyContent: "space-between",
          padding: "1rem",
        }}
      >
        <div>
          {/* The icon button */}
          <Link to="/profile" aria-label="Profile">
            <span
              className="rounded bg-amber-200 p-2"
              role="img"
              aria-hidden="true"
            >
              👤
            </span>
          </Link>
          <button
            onClick={() => void auth.signoutRedirect()}
            className="ml-4 cursor-pointer rounded-2xl bg-primary-fixed-dim p-2 text-white"
          >
            <Trans>Logout</Trans>
          </button>
        </div>
      </header>
      <main className="p-4">
        <Outlet />
      </main>
    </div>
  );
};

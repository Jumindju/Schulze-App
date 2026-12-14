import { useAuth } from "@zitadel/react-auth";
import { Navigate } from "react-router-dom";

export function SignOutCallback() {
  const auth = useAuth();

  if (auth.isLoading) return <p>Signing you in…</p>;
  if (auth.error) return <p>Sign-in failed: {auth.error.message}</p>;

  return <Navigate to={auth.isAuthenticated ? "/farm" : "/"} replace />;
}

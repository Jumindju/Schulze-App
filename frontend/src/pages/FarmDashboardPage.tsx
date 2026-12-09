import { useAuth } from "@zitadel/react-auth";
import { Navigate } from "react-router-dom";

export const FarmDashboardPage = () => {
  const auth = useAuth();

  if (!auth.isAuthenticated) {
    return <Navigate to="/" replace />;
  }

  return <p>Hello from farm dashboard!</p>;
};

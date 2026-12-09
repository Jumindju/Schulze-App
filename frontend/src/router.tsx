import { createBrowserRouter } from "react-router-dom";
import { RootLayout } from "./layouts/RootLayout";
import { HomePage } from "./pages/HomePage";
import { AuthenticatedLayout } from "./layouts/AuthenticatedLayout";
import ProfilePage from "./pages/ProfilePage";
import { FarmDashboardPage } from "./pages/FarmDashboardPage";
import { SignInCallback } from "./callback/SignInCallback";

export const router = createBrowserRouter([
  {
    path: "/",
    Component: RootLayout,
    children: [
      {
        index: true,
        Component: HomePage,
      },
      {
        path: "auth/callback",
        Component: SignInCallback,
      },
      {
        path: "auth/logout/callback",
        Component: SignInCallback,
      },
      {
        // This pathless route acts as a guard for all authenticated pages
        element: <AuthenticatedLayout />,
        children: [
          {
            path: "farm",
            element: <FarmDashboardPage />,
          },
          {
            path: "profile",
            element: <ProfilePage />,
          },
          // Add more authenticated routes here later
        ],
      },
    ],
  },
]);

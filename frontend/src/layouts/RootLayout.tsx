import { NavLink, Outlet } from "react-router-dom";

export const RootLayout = () => {
  return (
    <div>
      <nav className="flex w-full bg-surface-container p-2">
        <NavLink to="/" className="flex items-center gap-2">
          <span className="material-symbols-outlined rounded-full bg-primary p-2 text-white">
            agriculture
          </span>
          <span className="text-2xl font-bold text-primary">Schulze App</span>
        </NavLink>
      </nav>
      <main className="p-2 md:p-4">
        <Outlet />
      </main>
    </div>
  );
};

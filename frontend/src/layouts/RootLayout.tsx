import { NavLink, Outlet } from "react-router"

export const RootLayout = () => {
    return (
        <div>
            <nav className="w-full flex p-2 bg-surface-container">
                <NavLink to="/" className="flex items-center gap-2">
                    <span className="bg-primary p-2  rounded-full material-symbols-outlined text-white">
                        agriculture
                    </span>
                    <span className="text-primary text-2xl font-bold">
                        Test Title
                    </span>
                </NavLink>
            </nav>
            <main>
                <Outlet />
            </main>
        </div>
    )
}
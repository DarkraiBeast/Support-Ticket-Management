import { Link, useLocation } from "react-router-dom";
import { NavLink, useNavigate } from "react-router-dom";
import { logout } from "../services/authService";

function Sidebar() {
    const location = useLocation();
    const user = JSON.parse(localStorage.getItem("user") || "null");
    const navigate = useNavigate();

    const isAdmin = user?.role === "Admin";

    const handleLogout = () => {
        logout();
        navigate("/");
    };

    const activePath = location.pathname.startsWith("/tickets/")
        ? location.state?.from
        : location.pathname;

    const getMenuClass = (path) => `menu-item ${activePath === path ? "active" : ""}`;

    return (
       <aside className="sidebar">
            <div className="sidebar-top">
                <div className="sidebar-brand">
                    <div className="brand-icon">S</div>
                    <span>SupportDesk</span>
                </div>

                <div className="sidebar-menu">
                    <p className="menu-label">MENU</p>

                    <NavLink
                        to="/dashboard"
                        className={getMenuClass("/dashboard")}
                    >
                        Dashboard
                    </NavLink>

                    {user?.role === "User" && (
                        <NavLink
                            to="/my-tickets"
                            className={getMenuClass("/my-tickets")}
                        >
                            My Tickets
                        </NavLink>
                    )}

                    {/* {isAdmin && (
                        <NavLink
                            to="/tickets"
                            className={getMenuClass("/tickets")}
                        >
                            All Tickets
                        </NavLink>
                    )} */}

                    {!isAdmin && (
                        <NavLink
                            to="/create-ticket"
                            className={getMenuClass("/create-ticket")}
                        >
                            Create Ticket
                        </NavLink>
                    )}
                </div>
            </div>

            <div className="sidebar-footer">
                <div className="user-info">
                    <strong>{user?.name}</strong>
                    <span>{user?.role}</span>
                </div>

                <button onClick={handleLogout}>
                    Logout
                </button>
            </div>
        </aside>
    );
}

export default Sidebar;

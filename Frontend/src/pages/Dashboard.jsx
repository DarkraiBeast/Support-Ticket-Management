
import { useEffect, useState } from "react";
import { getTickets } from "../services/ticketService";
import Sidebar from "../components/Sidebar";
import { Link, useLocation } from "react-router-dom";

function Dashboard() {
    const location = useLocation();
    const user = JSON.parse(localStorage.getItem("user") || "null");
    const isAdmin = user?.role === "Admin";

    const [tickets, setTickets] = useState([]);
    const [status, setStatus] = useState("");
    const [page, setPage] = useState(1);
    const [totalCount, setTotalCount] = useState(0);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    const isMyTickets = location.pathname === "/my-tickets";
    const pageSize = 5;
    const [summary, setSummary] = useState({
        totalTickets: 0,
        openTickets: 0,
        inProgressTickets: 0,
        closedTickets: 0
    });

    const loadTickets = async () => {
        try {
            setLoading(true);
            setError("");

            const data = await getTickets(status, page, pageSize, isMyTickets);

            setTickets(data.items);
            setTotalCount(data.totalCount);


            setSummary(data.summary || {
                totalTickets: 0,
                openTickets: 0,
                inProgressTickets: 0,
                closedTickets: 0
            });
        } catch (error) {
            setError(error.message);
        } finally {
            setLoading(false);
        }

    };

    useEffect(() => {
        loadTickets();
    }, [status, page, isMyTickets]);

    const totalPages = Math.ceil(totalCount / pageSize);

    return (
        <div className="app-layout">
            <Sidebar />

            <main className="main-content">

                <div className="page-header">
                    <div>
                        <h1>{isAdmin ? "Admin Dashboard" : "My Dashboard"}</h1>
                        <p>
                            {isAdmin
                                ? "Manage and monitor all support tickets."
                                : "Manage and track your support requests."
                            }
                        </p>
                    </div>

                    {!isAdmin && (
                        <Link to="/create-ticket" className="primary-button">
                            + Create Ticket
                        </Link>
                    )}
                </div>

                <div className="stats-grid">

                    <div className="stat-card">
                        <span>Total Tickets</span>
                        <h2>{summary.totalTickets}</h2>
                    </div>

                    <div className="stat-card">
                        <span>Open</span>
                        <h2>{summary.openTickets}</h2>
                    </div>

                    <div className="stat-card">
                        <span>In Progress</span>
                        <h2>{summary.inProgressTickets}</h2>
                    </div>

                    <div className="stat-card">
                        <span>Closed</span>
                        <h2>{summary.closedTickets}</h2>
                    </div>

                </div>

                <div className="ticket-section">

                    <div className="ticket-filter section-header">
                        <h2>{isMyTickets  ? "My Tickets" : "All Tickets"}</h2>

                        <select
                            value={status}
                            onChange={(e) => {
                                setStatus(e.target.value);
                                setPage(1);
                            }}
                        >
                            <option value="">All Statuses</option>
                            <option value="Open">Open</option>
                            <option value="InProgress">In Progress</option>
                            <option value="Closed">Closed</option>
                        </select>
                    </div>

                    {loading && <p>Loading tickets...</p>}

                    {error && <p className="error-message">{error}</p>}

                    {!loading && !error && tickets.length === 0 && (
                        <p>No tickets found.</p>
                    )}

                    {!loading && tickets.map(ticket => (
                        <div className="ticket-row" key={ticket.id}>

                            <div>
                                <h3>{ticket.title}</h3>
                                <p>Ticket #{ticket.id}</p>

                                {isAdmin && (
                                    <p>Created by: {ticket.ownerName}</p>
                                )}

                                <small>
                                    {new Date(ticket.createdAt).toLocaleDateString()}
                                </small>
                            </div>

                            <div className="ticket-actions">
                                <span className={`status ${ticket.status.toLowerCase()}`}>
                                    {ticket.status === "InProgress" ? "In Progress" : ticket.status}
                                </span>

                                {(isAdmin || ticket.isOwner) && (
                                    <Link to={`/tickets/${ticket.id}`} state={{ from: location.pathname }}>
                                        View Details
                                    </Link>
                                )}
                            </div>

                        </div>
                    ))}

                    <div className="pagination">
                        <button
                            disabled={page <= 1}
                            onClick={() => setPage(page - 1)}
                        >
                            Previous
                        </button>

                        <span>Page {page} of {Math.max(totalPages, 1)}</span>

                        <button
                            disabled={page >= totalPages}
                            onClick={() => setPage(page + 1)}
                        >
                            Next
                        </button>
                    </div>

                </div>

            </main>
        </div>
    );
}

// function Dashboard() {
//     return (
//         <div style={{ padding: "30px", color: "black" }}>
//             <h1>Dashboard is working!</h1>
//             <p>React is rendering this page correctly.</p>
//         </div>
//     );
// }

export default Dashboard;

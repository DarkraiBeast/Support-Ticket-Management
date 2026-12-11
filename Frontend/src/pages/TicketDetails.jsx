
import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import Sidebar from "../components/Sidebar";

import {
    getTicketById,
    updateTicket,
    updateTicketStatus
} from "../services/ticketService";

function TicketDetails() {
    const { id } = useParams();
    const navigate = useNavigate();

    const user = JSON.parse(localStorage.getItem("user") || "null");
    const isAdmin = user?.role === "Admin";

    const [ticket, setTicket] = useState(null);
    const [title, setTitle] = useState("");
    const [description, setDescription] = useState("");
    const [status, setStatus] = useState("");
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState("");

    useEffect(() => {
        loadTicket();
    }, [id]);

    const loadTicket = async () => {
        try {
            setLoading(true);

            const data = await getTicketById(id);

            setTicket(data);
            setTitle(data.title);
            setDescription(data.description);
            setStatus(data.status);

        } catch (error) {
            setError(error.message);
        } finally {
            setLoading(false);
        }
    };

    const handleUpdate = async () => {
        try {
            setSaving(true);
            setError("");

            await updateTicket(id, {
                title,
                description
            });

            await loadTicket();

        } catch (error) {
            setError(error.message);
        } finally {
            setSaving(false);
        }
    };

    const handleStatusChange = async (e) => {
        const newStatus = e.target.value;

        try {
            setSaving(true);
            setError("");

            await updateTicketStatus(id, newStatus);

            setStatus(newStatus);
            await loadTicket();

        } catch (error) {
            setError(error.message);
        } finally {
            setSaving(false);
        }
    };

    const handleBack = () => {  navigate(location.state?.from || "/dashboard");};

    if (loading) return <p>Loading ticket...</p>;

    if (!ticket) {
        return (
            <div className="main-content">
                <p>{error || "Ticket not found."}</p>
                <button onClick={handleBack} className="primary-button">
                    ← Back
                </button>
            </div>
        );
    }

    const canEdit = !isAdmin && ticket.status === "Open";

    return (
        <div className="app-layout">
            <Sidebar />

            <main className="main-content">

                <button onClick={handleBack}>
                    ← Back to Tickets
                </button>

                <h1>Ticket Details</h1>

                <div className="ticket-form">

                    <p>Ticket #{ticket.id}</p>

                    <label>Title</label>

                    <input
                        value={title}
                        disabled={!canEdit}
                        onChange={(e) => setTitle(e.target.value)}
                    />

                    <label>Description</label>

                    <textarea
                        value={description}
                        disabled={!canEdit}
                        rows={6}
                        onChange={(e) => setDescription(e.target.value)}
                    />

                    <p>
                        Status: <strong>{ticket.status}</strong>
                    </p>

                    {isAdmin && (
                        <div>
                            <label>Change Ticket Status</label>

                            <select
                                value={status}
                                onChange={handleStatusChange}
                                disabled={saving}
                            >
                                <option value="Open">Open</option>
                                <option value="InProgress">In Progress</option>
                                <option value="Closed">Closed</option>
                            </select>
                        </div>
                    )}

                    {canEdit && (
                        <button
                            onClick={handleUpdate}
                            disabled={saving}
                        >
                            {saving ? "Saving..." : "Save Changes"}
                        </button>
                    )}

                    {error && <p className="error-message">{error}</p>}

                </div>

            </main>
        </div>
    );
}

export default TicketDetails;

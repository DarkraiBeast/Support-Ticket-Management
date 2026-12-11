
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import Sidebar from "../components/Sidebar";
import { createTicket } from "../services/ticketService";

function CreateTicket() {
    const navigate = useNavigate();

    const [title, setTitle] = useState("");
    const [description, setDescription] = useState("");
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");

    const handleSubmit = async (e) => {
        e.preventDefault();

        try {
            setLoading(true);
            setError("");

            await createTicket({
                title,
                description
            });

            navigate("/tickets");

        } catch (error) {
            setError(error.message);
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="app-layout">
            <Sidebar />

            <main className="main-content">

                <h1>Create Support Ticket</h1>
                <p>Describe your issue and submit a support request.</p>

                <form className="ticket-form" onSubmit={handleSubmit}>

                    <label>Ticket Title</label>

                    <input
                        type="text"
                        value={title}
                        onChange={(e) => setTitle(e.target.value)}
                        placeholder="Enter ticket title"
                        maxLength={150}
                        required
                    />

                    <label>Description</label>

                    <textarea
                        value={description}
                        onChange={(e) => setDescription(e.target.value)}
                        placeholder="Describe your issue..."
                        rows={6}
                        maxLength={2000}
                        required
                    />

                    {error && <p className="error-message">{error}</p>}

                    <button type="submit" disabled={loading}>
                        {loading ? "Submitting..." : "Submit Ticket"}
                    </button>

                    <button
                        type="button"
                        className="secondary-button"
                        onClick={() => navigate("/tickets")}
                    >
                        Cancel
                    </button>

                </form>

            </main>
        </div>
    );
}

export default CreateTicket;

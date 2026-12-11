import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";

import Login from "./pages/Login";
import Dashboard from "./pages/Dashboard";
import CreateTicket from "./pages/CreateTicket";
import TicketDetails from "./pages/TicketDetails";

import ProtectedRoute from "./components/ProtectedRoute";
import "./App.css";

function App() {
    return (
        <BrowserRouter>
            <Routes>

                <Route path="/" element={<Login />} />

                <Route element={<ProtectedRoute allowedRoles={["User", "Admin"]} />}>
                    <Route path="/dashboard" element={<Dashboard />} />
                    <Route path="/my-tickets" element={<Dashboard />} />
                    <Route path="/tickets" element={<Dashboard />} />
                    <Route path="/tickets/:id" element={<TicketDetails />} />
                </Route>

                <Route element={<ProtectedRoute allowedRoles={["User"]} />}>
                    <Route path="/create-ticket" element={<CreateTicket />} />
                </Route>

                <Route path="*" element={<Navigate to="/" replace />} />

            </Routes>
        </BrowserRouter>
    );
}

export default App;

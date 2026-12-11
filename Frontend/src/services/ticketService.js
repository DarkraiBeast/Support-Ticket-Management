
const API_URL = import.meta.env.VITE_API_URL;


async function apiRequest(url, options = {}) {
    const token = localStorage.getItem("token");

    const response = await fetch(`${API_URL}${url}`, {
        ...options,
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`,
            ...options.headers
        }
    });

    if (response.status === 204) return null;

    const data = await response.json().catch(() => null);

    if (!response.ok) {
        throw new Error(data?.message || "Something went wrong");
    }

    return data;
}


export const getTickets = (status = "", page = 1, pagesize=10, mine = false) => {
    const params = new URLSearchParams({
        page: page,
        pageSize: pagesize,
        mine: mine
    });

    if (status) {
        params.append("status", status);
    }

    return apiRequest(`/api/tickets?${params}`);
};


export const getTicketById = (id) => {                       
    return apiRequest(`/api/tickets/${id}`);
};

export const createTicket = (ticket) => {
    return apiRequest("/api/tickets", {
        method: "POST",
        body: JSON.stringify(ticket)
    });
};

export const updateTicket = (id, ticket) => {
    return apiRequest(`/api/tickets/${id}`, {
        method: "PUT",
        body: JSON.stringify(ticket)
    });
};

export const updateTicketStatus = (id, status) => {
    return apiRequest(`/api/tickets/${id}/status`, {
        method: "PUT",
        body: JSON.stringify({ status })
    });
};

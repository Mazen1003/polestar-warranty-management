const apiUrl = import.meta.env.VITE_API_URL ?? "";

export class ApiError extends Error {
  constructor(status, fieldErrors = {}) {
    super(`API-anropet misslyckades (${status}).`);
    this.status = status;
    this.fieldErrors = fieldErrors;
  }
}

async function request(path, { token, ...options } = {}) {
  const headers = { ...options.headers };
  if (token) headers.Authorization = `Bearer ${token}`;
  const response = await fetch(`${apiUrl}${path}`, { ...options, headers });
  if (!response.ok) {
    const problem = await response.json().catch(() => null);
    throw new ApiError(response.status, problem?.errors);
  }
  return response.json();
}

const sendJson = (method, body) => ({
  method,
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify(body),
});

export async function login(email, password) {
  const result = await request("/api/auth/login", sendJson("POST", { email, password }));
  return result.accessToken;
}

export const getCurrentUser = (token) => request("/api/auth/me", { token });
export const getCases = (token) => request("/api/cases", { token });
export const getCaseQueue = (token) => request("/api/cases/queue", { token });
export const getCase = (token, id) => request(`/api/cases/${id}`, { token });
export const getCaseHistory = (token, id) => request(`/api/cases/${id}/history`, { token });
export const createDraft = (token, input) => request("/api/cases", { token, ...sendJson("POST", input) });
export const updateDraft = (token, id, input) => request(`/api/cases/${id}`, { token, ...sendJson("PUT", input) });
export const submitCase = (token, id) => request(`/api/cases/${id}/submit`, { token, method: "POST" });
export const takeCase = (token, id) => request(`/api/cases/${id}/assign`, { token, method: "PATCH" });

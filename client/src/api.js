const apiUrl = import.meta.env.VITE_API_URL ?? "";

export class ApiError extends Error {
  constructor(status) {
    super(`API-anropet misslyckades (${status}).`);
    this.status = status;
  }
}

async function request(path, { token, ...options } = {}) {
  const headers = { ...options.headers };
  if (token) headers.Authorization = `Bearer ${token}`;
  const response = await fetch(`${apiUrl}${path}`, { ...options, headers });
  if (!response.ok) throw new ApiError(response.status);
  return response.json();
}

export async function login(email, password) {
  const result = await request("/api/auth/login", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ email, password }),
  });
  return result.accessToken;
}

export const getCurrentUser = (token) => request("/api/auth/me", { token });
export const getCases = (token) => request("/api/cases", { token });

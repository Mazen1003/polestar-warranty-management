import { useState } from "react";
import { login } from "./api.js";

export default function LoginPage({ message, onLogin }) {
  const [error, setError] = useState("");
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    setError("");
    setSubmitting(true);
    try {
      onLogin(await login(form.get("email"), form.get("password")));
    } catch (e) {
      setError(e.status === 401 ? "Fel e-postadress eller lösenord." : "Det gick inte att nå servern. Försök igen.");
      setSubmitting(false);
    }
  }

  return (
    <main className="login">
      <form className="card login-card" onSubmit={handleSubmit}>
        <h1>Logga in</h1>
        <label htmlFor="email">E-postadress</label>
        <input id="email" name="email" type="email" placeholder="Ange e-postadress" autoComplete="username" required />
        <label htmlFor="password">Lösenord</label>
        <input id="password" name="password" type="password" autoComplete="current-password" required />
        {(error || message) && <p className="error" role="alert">{error || message}</p>}
        <button type="submit" disabled={submitting}>{submitting ? "Loggar in…" : "Logga in"}</button>
      </form>
      <p className="muted">Fiktivt utbildningscase. All data är påhittad och tjänsten tillhör inget företag.</p>
    </main>
  );
}

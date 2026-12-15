import { useCallback, useEffect, useState } from "react";
import { getCurrentUser } from "./api.js";
import CasesPage from "./CasesPage.jsx";
import LoginPage from "./LoginPage.jsx";

const storageKey = "accessToken";

export default function App() {
  // sessionStorage: inloggningen överlever en omladdning men försvinner när fliken stängs.
  const [token, setToken] = useState(() => sessionStorage.getItem(storageKey));
  const [user, setUser] = useState(null);
  const [message, setMessage] = useState("");

  const handleLogin = useCallback((newToken) => {
    sessionStorage.setItem(storageKey, newToken);
    setMessage("");
    setToken(newToken);
  }, []);

  const endSession = useCallback((reason = "") => {
    sessionStorage.removeItem(storageKey);
    setToken(null);
    setUser(null);
    setMessage(reason);
  }, []);

  const handleUnauthorized = useCallback(() => endSession("Du har loggats ut. Logga in igen."), [endSession]);

  useEffect(() => {
    if (!token) return;
    let active = true;
    getCurrentUser(token)
      .then((result) => active && setUser(result))
      .catch((e) => {
        if (!active) return;
        if (e.status === 401) handleUnauthorized();
        else endSession("Det gick inte att nå servern. Försök igen.");
      });
    return () => { active = false; };
  }, [token, endSession, handleUnauthorized]);

  return (
    <>
      <header className="topbar">
        <strong>Warranty &amp; Goodwill Management</strong>
        {user && <span>{user.role}</span>}
        {user && <button type="button" onClick={() => endSession()}>Logga ut</button>}
      </header>
      {!token && <LoginPage message={message} onLogin={handleLogin} />}
      {token && !user && <main className="page"><p role="status">Laddar…</p></main>}
      {token && user && <CasesPage token={token} user={user} onUnauthorized={handleUnauthorized} />}
    </>
  );
}

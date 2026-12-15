import { useEffect, useState } from "react";
import { getCases } from "./api.js";
import { formatCost, formatId, isAdvisor } from "./format.js";

const headings = {
  Servicerådgivare: "Verkstadens ärenden",
  Handläggare: "Gemensam ärendekö",
  Teamledare: "Samtliga ärenden",
};

export default function CasesPage({ token, user, onUnauthorized, onCreate, onOpen }) {
  const [cases, setCases] = useState(null);
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    let active = true;
    getCases(token)
      .then((result) => active && setCases(result))
      .catch((e) => {
        if (!active) return;
        if (e.status === 401) onUnauthorized();
        else setFailed(true);
      });
    return () => { active = false; };
  }, [token, onUnauthorized]);

  return (
    <main className="page">
      <div className="heading">
        <h1>{headings[user.role]}</h1>
        {isAdvisor(user) && <button type="button" onClick={onCreate}>Skapa ärende</button>}
      </div>
      {user.workshopName && <p className="muted">{user.workshopName}</p>}
      {failed && <p className="error" role="alert">Ärendena kunde inte hämtas. Ladda om sidan och försök igen.</p>}
      {!failed && !cases && <p role="status">Hämtar ärenden…</p>}
      {cases?.length === 0 && <p>Det finns inga ärenden att visa.</p>}
      {cases?.length > 0 && (
        <div className="card table-card">
          <table>
            <thead>
              <tr><th>ID</th><th>Chassinummer</th><th>Typ</th><th>Status</th><th>Kostnad</th><th>Prioritet</th></tr>
            </thead>
            <tbody>
              {cases.map((c) => (
                <tr key={c.id}>
                  <td><button type="button" className="link" onClick={() => onOpen(c.id)}>{formatId(c.id)}</button></td>
                  <td>{c.vin ?? "–"}</td>
                  <td>{c.requestedType ?? "–"}</td>
                  <td>{c.status}</td>
                  <td>{formatCost(c.estimatedCost)}</td>
                  <td>{c.vehicleAtWorkshop ? "Bil kvar" : "Normal"}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </main>
  );
}

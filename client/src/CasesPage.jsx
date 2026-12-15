import { useEffect, useState } from "react";
import { getCases } from "./api.js";

const headings = {
  Servicerådgivare: "Verkstadens ärenden",
  Handläggare: "Gemensam ärendekö",
  Teamledare: "Samtliga ärenden",
};

const formatId = (id) => `Ä-${String(id).padStart(3, "0")}`;
const formatCost = (cost) => `${cost.toLocaleString("sv-SE")} kr`;

export default function CasesPage({ token, user, onUnauthorized }) {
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
      <h1>{headings[user.role]}</h1>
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
                  <td>{formatId(c.id)}</td>
                  <td>{c.vin}</td>
                  <td>{c.requestedType}</td>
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

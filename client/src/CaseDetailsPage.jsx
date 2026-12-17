import { useEffect, useState } from "react";
import { getCase, getCaseHistory, submitCase, takeCase } from "./api.js";
import { draftStatus, formatCost, formatDateTime, formatId, formatMileage, isAdvisor, isHandler, submittedStatus } from "./format.js";

export default function CaseDetailsPage({ token, user, id, justSaved, onEdit, onBack, onUnauthorized }) {
  const [details, setDetails] = useState(null);
  const [history, setHistory] = useState([]);
  const [message, setMessage] = useState("");
  const [working, setWorking] = useState(false);

  useEffect(() => {
    let active = true;
    Promise.all([getCase(token, id), getCaseHistory(token, id)])
      .then(([caseResult, historyResult]) => {
        if (!active) return;
        setDetails(caseResult);
        setHistory(historyResult);
      })
      .catch((e) => {
        if (!active) return;
        if (e.status === 401) onUnauthorized();
        else setMessage(e.status === 404 ? "Ärendet finns inte eller så saknar du behörighet." : "Ärendet kunde inte hämtas. Försök igen.");
      });
    return () => { active = false; };
  }, [token, id, onUnauthorized]);

  async function runAction(action, conflictMessage) {
    setMessage("");
    setWorking(true);
    try {
      setDetails(await action(token, id));
      setHistory(await getCaseHistory(token, id));
    } catch (e) {
      if (e.status === 401) return onUnauthorized();
      if (e.status === 400) setMessage(`Ärendet kan inte skickas in än. ${Object.values(e.fieldErrors).flat().join(" ")}`);
      else if (e.status === 409) setMessage(conflictMessage);
      else setMessage("Något gick fel. Försök igen.");
    }
    setWorking(false);
  }

  const isDraft = details?.status === draftStatus;
  const canTake = isHandler(user) && details?.status === submittedStatus && !details.isAssigned;

  return (
    <main className="page">
      <h1>{justSaved && isDraft ? "Ärende sparat som utkast" : `Ärende ${formatId(id)}`}</h1>
      {!details && !message && <p role="status">Hämtar ärendet…</p>}
      {details && (
        <section className="card details">
          <h2>{formatId(details.id)} / {details.status}</h2>
          <dl>
            <div><dt>Verkstad</dt><dd>{details.workshopName}</dd></div>
            <div><dt>Chassinummer</dt><dd>{details.vin ?? "–"}</dd></div>
            <div><dt>Typ</dt><dd>{details.requestedType ?? "–"}</dd></div>
            <div><dt>Kostnad</dt><dd>{formatCost(details.estimatedCost)}</dd></div>
            <div><dt>Mätarställning</dt><dd>{formatMileage(details.mileage)}</dd></div>
            <div><dt>Bilmodell</dt><dd>{details.vehicleModel ?? "–"}</dd></div>
            <div><dt>Första registreringsdatum</dt><dd>{details.firstRegistrationDate?.slice(0, 10) ?? "–"}</dd></div>
            <div><dt>Bilen står kvar på verkstaden</dt><dd>{details.vehicleAtWorkshop ? "Ja" : "Nej"}</dd></div>
            {details.handlerName && <div><dt>Handläggare</dt><dd>{details.handlerName}</dd></div>}
            <div className="wide"><dt>Felbeskrivning</dt><dd>{details.faultDescription ?? "–"}</dd></div>
          </dl>
        </section>
      )}
      {details && (
        <section className="card details">
          <h2>Historik</h2>
          {history.length === 0 && <p className="muted">Inga händelser är registrerade.</p>}
          <ol className="history">
            {history.map((h, index) => (
              <li key={index}>{h.description} • {h.userName ? `${h.userName} (${h.userRole})` : h.userRole} • {formatDateTime(h.createdAt)}</li>
            ))}
          </ol>
        </section>
      )}
      {message && <p className="error" role="alert">{message}</p>}
      <div className="actions">
        {isDraft && isAdvisor(user) && (
          <>
            <button type="button" onClick={() => onEdit(details)} disabled={working}>Redigera utkast</button>
            <button type="button" onClick={() => runAction(submitCase, "Ärendet är redan inskickat.")} disabled={working}>Skicka in</button>
          </>
        )}
        {canTake && (
          <button type="button" onClick={() => runAction(takeCase, "Ärendet finns inte längre i kön.")} disabled={working}>Ta ärende</button>
        )}
        <button type="button" onClick={onBack}>Till ärendelista</button>
      </div>
    </main>
  );
}

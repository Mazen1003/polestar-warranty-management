import { useEffect, useState } from "react";
import { getCase, submitCase } from "./api.js";
import { draftStatus, formatCost, formatId, formatMileage, isAdvisor } from "./format.js";

export default function CaseDetailsPage({ token, user, id, justSaved, onEdit, onBack, onUnauthorized }) {
  const [details, setDetails] = useState(null);
  const [message, setMessage] = useState("");
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    let active = true;
    getCase(token, id)
      .then((result) => active && setDetails(result))
      .catch((e) => {
        if (!active) return;
        if (e.status === 401) onUnauthorized();
        else setMessage(e.status === 404 ? "Ärendet finns inte eller så saknar du behörighet." : "Ärendet kunde inte hämtas. Försök igen.");
      });
    return () => { active = false; };
  }, [token, id, onUnauthorized]);

  async function handleSubmitCase() {
    setMessage("");
    setSubmitting(true);
    try {
      setDetails(await submitCase(token, id));
    } catch (e) {
      if (e.status === 401) return onUnauthorized();
      if (e.status === 400) setMessage(`Ärendet kan inte skickas in än. ${Object.values(e.fieldErrors).flat().join(" ")}`);
      else if (e.status === 409) setMessage("Ärendet är redan inskickat.");
      else setMessage("Något gick fel. Försök igen.");
    }
    setSubmitting(false);
  }

  const isDraft = details?.status === draftStatus;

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
            <div className="wide"><dt>Felbeskrivning</dt><dd>{details.faultDescription ?? "–"}</dd></div>
          </dl>
        </section>
      )}
      {message && <p className="error" role="alert">{message}</p>}
      <div className="actions">
        {isDraft && isAdvisor(user) && (
          <>
            <button type="button" onClick={() => onEdit(details)} disabled={submitting}>Redigera utkast</button>
            <button type="button" onClick={handleSubmitCase} disabled={submitting}>Skicka in</button>
          </>
        )}
        <button type="button" onClick={onBack}>Till ärendelista</button>
      </div>
    </main>
  );
}

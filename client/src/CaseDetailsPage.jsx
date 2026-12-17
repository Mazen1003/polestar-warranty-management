import { useEffect, useState } from "react";
import {
  approveAmount, complementCase, decideCase, getCase, getCaseHistory, rejectAmount, requestInformation, submitCase, takeCase,
} from "./api.js";
import CommentSection from "./CommentSection.jsx";
import DecisionForm from "./DecisionForm.jsx";
import DecisionList from "./DecisionList.jsx";
import {
  awaitingApprovalStatus, draftStatus, formatAuthor, formatCost, formatDateTime, formatId, formatMileage, isAdvisor, isHandler, isTeamLeader,
  needsInformationStatus, submittedStatus,
} from "./format.js";
import MessageForm from "./MessageForm.jsx";

export default function CaseDetailsPage({ token, user, id, justSaved, onEdit, onBack, onUnauthorized }) {
  const [details, setDetails] = useState(null);
  const [history, setHistory] = useState([]);
  const [message, setMessage] = useState("");
  // Vilket formulär felen hör till, så att de visas på rätt ställe.
  const [formErrors, setFormErrors] = useState({ form: "", errors: {} });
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

  async function runAction(action, { form = "", input } = {}) {
    setMessage("");
    setFormErrors({ form: "", errors: {} });
    setWorking(true);
    try {
      setDetails(await action(token, id, input));
      setHistory(await getCaseHistory(token, id));
    } catch (e) {
      if (e.status === 401) return onUnauthorized();
      if (e.status === 400 && form) setFormErrors({ form, errors: e.fieldErrors });
      else if (e.status === 400) setMessage(`Ärendet kan inte skickas in än. ${Object.values(e.fieldErrors).flat().join(" ")}`);
      else if (e.status === 409) setMessage(e.title);
      else setMessage("Något gick fel. Försök igen.");
    }
    setWorking(false);
  }

  const errorsFor = (form) => (formErrors.form === form ? formErrors.errors : {});
  const status = details?.status;
  const isDraft = status === draftStatus;
  const canComplement = isAdvisor(user) && status === needsInformationStatus;
  const canTake = isHandler(user) && status === submittedStatus && !details.isAssigned;
  const canHandle = isHandler(user) && status === submittedStatus && details.isAssignedToMe;
  const canReviewAmount = isTeamLeader(user) && status === awaitingApprovalStatus;
  const informationRequest = canComplement && history.findLast((h) => h.newStatus === needsInformationStatus && h.previousStatus !== h.newStatus);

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
            <div><dt>{isDraft ? "Typ" : "Föreslagen typ"}</dt><dd>{details.requestedType ?? "–"}</dd></div>
            <div><dt>Uppskattad kostnad</dt><dd>{formatCost(details.estimatedCost)}</dd></div>
            <div><dt>Mätarställning</dt><dd>{formatMileage(details.mileage)}</dd></div>
            <div><dt>Bilmodell</dt><dd>{details.vehicleModel ?? "–"}</dd></div>
            <div><dt>Första registreringsdatum</dt><dd>{details.firstRegistrationDate?.slice(0, 10) ?? "–"}</dd></div>
            <div><dt>Bilen står kvar på verkstaden</dt><dd>{details.vehicleAtWorkshop ? "Ja" : "Nej"}</dd></div>
            {details.handlerName && <div><dt>Handläggare</dt><dd>{details.handlerName}</dd></div>}
            <div className="wide"><dt>Felbeskrivning</dt><dd>{details.faultDescription ?? "–"}</dd></div>
          </dl>
        </section>
      )}
      {details?.decisions.length > 0 && <DecisionList decisions={details.decisions} />}
      {message && <p className="error" role="alert">{message}</p>}
      {canHandle && (
        <>
          <DecisionForm
            details={details}
            errors={errorsFor("decision")}
            disabled={working}
            onSubmit={(input) => runAction(decideCase, { form: "decision", input })}
          />
          <MessageForm
            title="Begär komplettering"
            label="Vilken information saknas? *"
            submitLabel="Skicka begäran"
            errors={errorsFor("request")}
            disabled={working}
            onSubmit={(input) => runAction(requestInformation, { form: "request", input })}
          />
        </>
      )}
      {canComplement && (
        <MessageForm
          title="Komplettera ärende"
          label="Komplettering *"
          submitLabel="Skicka tillbaka"
          errors={errorsFor("complement")}
          disabled={working}
          onSubmit={(input) => runAction(complementCase, { form: "complement", input })}
        >
          {informationRequest && <p className="text">{informationRequest.description}</p>}
          <p className="muted">Behöver du ändra ärendets uppgifter? Välj Redigera uppgifter innan du skickar tillbaka.</p>
        </MessageForm>
      )}
      {details && (
        <section className="card details">
          <h2>Historik</h2>
          {history.length === 0 && <p className="muted">Inga händelser är registrerade.</p>}
          <ol className="history">
            {history.map((h, index) => (
              <li key={index}>{h.description} • {formatAuthor(h)} • {formatDateTime(h.createdAt)}</li>
            ))}
          </ol>
        </section>
      )}
      {details && <CommentSection token={token} user={user} id={id} onUnauthorized={onUnauthorized} />}
      <div className="actions">
        {isDraft && isAdvisor(user) && (
          <>
            <button type="button" onClick={() => onEdit(details)} disabled={working}>Redigera utkast</button>
            <button type="button" onClick={() => runAction(submitCase)} disabled={working}>Skicka in</button>
          </>
        )}
        {canComplement && <button type="button" onClick={() => onEdit(details)} disabled={working}>Redigera uppgifter</button>}
        {canTake && <button type="button" onClick={() => runAction(takeCase)} disabled={working}>Ta ärende</button>}
        {canReviewAmount && (
          <>
            <button type="button" onClick={() => runAction(approveAmount)} disabled={working}>Godkänn belopp</button>
            <button type="button" onClick={() => runAction(rejectAmount)} disabled={working}>Avslå belopp</button>
          </>
        )}
        <button type="button" onClick={onBack}>Till ärendelista</button>
      </div>
    </main>
  );
}

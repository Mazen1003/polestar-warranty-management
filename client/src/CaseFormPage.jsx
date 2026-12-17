import { useState } from "react";
import { createDraft, submitCase, updateDraft } from "./api.js";
import Field from "./Field.jsx";
import { formatId, needsInformationStatus } from "./format.js";

const toNumber = (value) => (value === "" ? null : Number(value));

function readForm(form) {
  const data = new FormData(form);
  return {
    vin: data.get("vin"),
    mileage: toNumber(data.get("mileage")),
    requestedType: data.get("requestedType") || null,
    estimatedCost: toNumber(data.get("estimatedCost")),
    faultDescription: data.get("faultDescription"),
    vehicleAtWorkshop: data.has("vehicleAtWorkshop"),
    vehicleModel: data.get("vehicleModel"),
    firstRegistrationDate: data.get("firstRegistrationDate") || null,
  };
}

export default function CaseFormPage({ token, draft, onDone, onBack, onUnauthorized }) {
  // Sparas när utkastet har skapats, så att ett nytt försök uppdaterar samma ärende.
  const [draftId, setDraftId] = useState(draft?.id);
  const [errors, setErrors] = useState({});
  const [message, setMessage] = useState("");
  const [saving, setSaving] = useState(false);
  const isComplement = draft?.status === needsInformationStatus;

  async function handleSubmit(event) {
    event.preventDefault();
    const submit = event.nativeEvent.submitter?.value === "submit";
    const input = readForm(event.currentTarget);
    let id = draftId;
    let saved = false;
    setErrors({});
    setMessage("");
    setSaving(true);
    try {
      id = (id ? await updateDraft(token, id, input) : await createDraft(token, input)).id;
      saved = true;
      setDraftId(id);
      if (submit) await submitCase(token, id);
      onDone(id);
    } catch (e) {
      setSaving(false);
      if (e.status === 401) return onUnauthorized();
      const savedNote = saved && !isComplement ? " Uppgifterna är sparade som utkast." : "";
      if (e.status === 400) {
        setErrors(e.fieldErrors);
        setMessage(`Kontrollera de markerade fälten.${savedNote}`);
      } else if (e.status === 409) setMessage(e.title);
      else setMessage(`Något gick fel. Försök igen.${savedNote}`);
    }
  }

  return (
    <main className="page">
      <h1>{draft ? `Redigera ${formatId(draft.id)}` : "Skapa ärende"}</h1>
      <form className="card form-card" onSubmit={handleSubmit}>
        <div className="fields">
          <Field name="vin" label="Chassinummer *" errors={errors} defaultValue={draft?.vin ?? ""} />
          <Field name="mileage" label="Mätarställning (km) *" errors={errors} type="number" min="0" step="1" max="2147483647" defaultValue={draft?.mileage ?? ""} />
          <Field name="requestedType" label="Typ *" errors={errors} defaultValue={draft?.requestedType ?? ""}>
            {(props) => (
              <select {...props}>
                <option value="">Välj typ</option>
                <option>Garanti</option>
                <option>Goodwill</option>
              </select>
            )}
          </Field>
          <Field name="estimatedCost" label="Uppskattad kostnad (kr) *" errors={errors} type="number" min="0" step="0.01" defaultValue={draft?.estimatedCost ?? ""} />
          <Field name="vehicleModel" label="Bilmodell" errors={errors} defaultValue={draft?.vehicleModel ?? ""} />
          <Field name="firstRegistrationDate" label="Första registreringsdatum" errors={errors} type="date" defaultValue={draft?.firstRegistrationDate?.slice(0, 10) ?? ""} />
          <Field name="faultDescription" label="Felbeskrivning *" errors={errors} defaultValue={draft?.faultDescription ?? ""}>
            {(props) => <textarea rows="4" {...props} />}
          </Field>
        </div>
        <label className="checkbox">
          <input name="vehicleAtWorkshop" type="checkbox" defaultChecked={draft?.vehicleAtWorkshop} />
          Bilen står kvar på verkstaden
        </label>
        <p className="muted">
          {isComplement ? "Fält med * måste vara ifyllda." : "Fält med * krävs för att skicka in. Ett utkast kan sparas utan dem."}
        </p>
        {message && <p className="error" role="alert">{message}</p>}
        <div className="actions">
          <button type="submit" value="draft" disabled={saving}>{isComplement ? "Spara ändringar" : "Spara utkast"}</button>
          {!isComplement && <button type="submit" value="submit" disabled={saving}>Skicka in</button>}
          <button type="button" onClick={onBack} disabled={saving}>Tillbaka</button>
        </div>
      </form>
    </main>
  );
}

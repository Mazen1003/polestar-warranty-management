import { useState } from "react";
import Field from "./Field.jsx";
import { formatCost } from "./format.js";

const approvalLimit = 20000;

function guidelineText({ vehicleAgeYears, meetsGuideline }) {
  if (vehicleAgeYears == null) return "Bilens ålder kan inte beräknas eftersom första registreringsdatum saknas.";
  const age = `Bilen är ${vehicleAgeYears} år.`;
  if (meetsGuideline == null) return age;
  return `${age} ${meetsGuideline ? "Riktlinjen är uppfylld." : "Riktlinjen är inte uppfylld."}`;
}

export default function DecisionForm({ details, errors, disabled, onSubmit }) {
  const [outcome, setOutcome] = useState("");
  const [amount, setAmount] = useState("");

  const isPartial = outcome === "Delvis godkänt";
  const approvedAmount = { Godkänt: details.estimatedCost, "Delvis godkänt": Number(amount), Avslaget: 0 }[outcome] ?? 0;

  function handleSubmit(event) {
    event.preventDefault();
    const data = new FormData(event.currentTarget);
    onSubmit({
      caseType: data.get("caseType"),
      outcome,
      approvedAmount: isPartial && amount !== "" ? Number(amount) : null,
      motivation: data.get("motivation"),
    });
  }

  return (
    <form className="card details" onSubmit={handleSubmit}>
      <h2>Fatta beslut</h2>
      <p>
        Riktlinje för goodwill: yngre än fem år och under 100 000 km. {guidelineText(details.goodwill)} Du gör den slutliga bedömningen.
      </p>
      <div className="fields">
        <Field name="caseType" label="Fastställd ärendetyp *" errors={errors} defaultValue={details.requestedType}>
          {(props) => <select {...props}><option>Garanti</option><option>Goodwill</option></select>}
        </Field>
        <Field name="outcome" label="Beslut *" errors={errors} value={outcome} onChange={(e) => setOutcome(e.target.value)}>
          {(props) => (
            <select {...props}>
              <option value="">Välj beslut</option>
              <option>Godkänt</option>
              <option>Delvis godkänt</option>
              <option>Avslaget</option>
            </select>
          )}
        </Field>
        {isPartial && (
          <Field name="approvedAmount" label="Godkänt belopp (kr) *" errors={errors} type="number" min="0" step="0.01" value={amount} onChange={(e) => setAmount(e.target.value)} />
        )}
        <Field name="motivation" label="Motivering *" errors={errors}>{(props) => <textarea rows="4" {...props} />}</Field>
      </div>
      {outcome && <p>Godkänt belopp: {formatCost(approvedAmount)}.{approvedAmount > approvalLimit && " Över 20 000 kr krävs teamledarens godkännande."}</p>}
      <div className="actions"><button type="submit" disabled={disabled}>Spara beslut</button></div>
    </form>
  );
}

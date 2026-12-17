import { formatCost, formatDateTime } from "./format.js";

const approvalTexts = {
  Väntar: "Väntar på teamledarens godkännande.",
  Godkänd: "Beloppet är godkänt av teamledaren.",
  Avslagen: "Teamledaren avslog beloppet. Beslutet gäller inte.",
};

export default function DecisionList({ decisions }) {
  return (
    <section className="card details">
      <h2>Beslut</h2>
      {decisions.map((d) => (
        <article className="decision" key={d.decidedAt}>
          <h3>{d.outcome} • {formatCost(d.approvedAmount)}</h3>
          <p>Ärendetyp: {d.caseType}</p>
          <p className="text">Motivering: {d.motivation}</p>
          {approvalTexts[d.approvalStatus] && <p>{approvalTexts[d.approvalStatus]}</p>}
          <p className="muted">{formatDateTime(d.decidedAt)}</p>
        </article>
      ))}
    </section>
  );
}

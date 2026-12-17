import { useEffect, useState } from "react";
import { getStatistics } from "./api.js";
import { isTeamLeader } from "./format.js";

const missing = "Underlag saknas";
const formatDays = (days) => (days == null ? missing : `${days.toLocaleString("sv-SE", { maximumFractionDigits: 1 })} arbetsdagar`);
const formatPercent = (percent) => (percent == null ? missing : `${Math.round(percent)} %`);

function Tile({ label, value }) {
  return (
    <div className="card tile">
      <dt>{label}</dt>
      <dd>{value}</dd>
    </div>
  );
}

function StatisticsTable({ title, note, headers, rows, emptyText }) {
  return (
    <section className="card details">
      <h2>{title}</h2>
      {note && <p className="muted">{note}</p>}
      {rows.length === 0 ? <p>{emptyText}</p> : (
        <div className="table-scroll">
          <table>
            <thead><tr>{headers.map((h) => <th key={h}>{h}</th>)}</tr></thead>
            <tbody>
              {rows.map((row, index) => (
                <tr key={index}>{row.map((cell, column) => <td key={column}>{cell}</td>)}</tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
}

async function loadStatistics(token, user) {
  const names = ["decision-time", "approval-rate", "case-types", "workshops", "vehicle-models"];
  // Beslutstid per handläggare får bara hämtas av teamledaren.
  if (isTeamLeader(user)) names.push("handlers");
  const [decisionTime, approvals, caseTypes, workshops, faults, handlers] =
    await Promise.all(names.map((name) => getStatistics(token, name)));
  return { decisionTime, approvals, caseTypes, workshops, faults, handlers };
}

export default function StatisticsPage({ token, user, onBack, onUnauthorized }) {
  const [data, setData] = useState(null);
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    let active = true;
    loadStatistics(token, user)
      .then((result) => active && setData(result))
      .catch((e) => {
        if (!active) return;
        if (e.status === 401) onUnauthorized();
        else setFailed(true);
      });
    return () => { active = false; };
  }, [token, user, onUnauthorized]);

  return (
    <main className="page">
      <h1>Beslutstid och statistik</h1>
      <p>Mål: beslut inom två arbetsdagar. Väntetid hos verkstaden och helger räknas bort.</p>
      {failed && <p className="error" role="alert">Statistiken kunde inte hämtas. Ladda om sidan och försök igen.</p>}
      {!failed && !data && <p role="status">Hämtar statistik…</p>}
      {data && (
        <>
          <dl className="tiles">
            <Tile label="Genomsnittlig beslutstid" value={formatDays(data.decisionTime.averageWorkingDays)} />
            <Tile label="Inom två arbetsdagar" value={formatPercent(data.decisionTime.withinTargetPercent)} />
            <Tile label="Andel godkända" value={formatPercent(data.approvals.approvedPercent)} />
            <Tile label="Beslutade ärenden" value={data.decisionTime.decidedCases} />
          </dl>
          {data.handlers && (
            <StatisticsTable
              title="Beslutstid per handläggare"
              note="Visas endast för teamledaren."
              headers={["Handläggare", "Beslutade ärenden", "Genomsnittlig beslutstid"]}
              rows={data.handlers.map((h) => [h.handlerName, h.decidedCases, formatDays(h.averageWorkingDays)])}
              emptyText={`${missing}.`}
            />
          )}
          <StatisticsTable
            title="Beslut per ärendetyp"
            headers={["Ärendetyp", "Ärenden", "Godkänt", "Delvis godkänt", "Avslaget", "Andel godkända"]}
            rows={data.caseTypes.map(({ caseType, cases, decisions }) => [
              caseType, cases, decisions.approved, decisions.partlyApproved, decisions.rejected, formatPercent(decisions.approvedPercent),
            ])}
          />
          <StatisticsTable
            title="Ärenden per verkstad"
            headers={["Verkstad", "Ärenden"]}
            rows={data.workshops.map((w) => [w.workshopName, w.cases])}
            emptyText="Det finns inga inskickade ärenden."
          />
          <StatisticsTable
            title="Återkommande fel per bilmodell"
            note="Minst två ärenden med samma bilmodell och felbeskrivning."
            headers={["Bilmodell", "Fel", "Ärenden"]}
            rows={data.faults.map((f) => [f.vehicleModel, f.faultDescription, f.cases])}
            emptyText="Inga återkommande fel hittades."
          />
        </>
      )}
      <div className="actions"><button type="button" onClick={onBack}>Till ärendelista</button></div>
    </main>
  );
}

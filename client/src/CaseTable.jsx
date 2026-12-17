import { formatCost, formatId } from "./format.js";

export default function CaseTable({ cases, showHandler, onOpen }) {
  return (
    <div className="card table-card">
      <table>
        <thead>
          <tr>
            <th>ID</th><th>Chassinummer</th><th>Typ</th><th>Status</th><th>Kostnad</th><th>Prioritet</th>
            {showHandler && <th>Handläggare</th>}
          </tr>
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
              {showHandler && <td>{c.handlerName ?? "–"}</td>}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

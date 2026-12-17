import { useEffect, useState } from "react";
import { getCaseQueue, getCases } from "./api.js";
import CaseTable from "./CaseTable.jsx";
import { isAdvisor, isHandler } from "./format.js";

const headings = {
  Servicerådgivare: "Verkstadens ärenden",
  Handläggare: "Gemensam ärendekö",
  Teamledare: "Samtliga ärenden",
};

async function loadLists(token, user) {
  if (!isHandler(user)) return { main: await getCases(token) };
  const [queue, all] = await Promise.all([getCaseQueue(token), getCases(token)]);
  const queued = new Set(queue.map((c) => c.id));
  return { main: queue, others: all.filter((c) => !queued.has(c.id)) };
}

export default function CasesPage({ token, user, onUnauthorized, onCreate, onOpen, onShowStatistics }) {
  const [lists, setLists] = useState(null);
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    let active = true;
    loadLists(token, user)
      .then((result) => active && setLists(result))
      .catch((e) => {
        if (!active) return;
        if (e.status === 401) onUnauthorized();
        else setFailed(true);
      });
    return () => { active = false; };
  }, [token, user, onUnauthorized]);

  return (
    <main className="page">
      <div className="heading">
        <h1>{headings[user.role]}</h1>
        {isAdvisor(user)
          ? <button type="button" onClick={onCreate}>Skapa ärende</button>
          : <button type="button" onClick={onShowStatistics}>Statistik</button>}
      </div>
      {user.workshopName && <p className="muted">{user.workshopName}</p>}
      {isHandler(user) && <p>Bilar kvar på verkstaden först, därefter äldsta ärende först.</p>}
      {failed && <p className="error" role="alert">Ärendena kunde inte hämtas. Ladda om sidan och försök igen.</p>}
      {!failed && !lists && <p role="status">Hämtar ärenden…</p>}
      {lists?.main.length === 0 && <p>{isHandler(user) ? "Kön är tom." : "Det finns inga ärenden att visa."}</p>}
      {lists?.main.length > 0 && <CaseTable cases={lists.main} showHandler={!isAdvisor(user) && !isHandler(user)} onOpen={onOpen} />}
      {lists?.others?.length > 0 && (
        <>
          <h2>Övriga ärenden</h2>
          <CaseTable cases={lists.others} showHandler onOpen={onOpen} />
        </>
      )}
    </main>
  );
}

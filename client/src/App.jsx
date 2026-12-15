import { useEffect, useState } from "react";
const apiUrl = import.meta.env.VITE_API_URL ?? "";
export default function App() {
 const [state, setState] = useState("loading");
 useEffect(() => { const controller = new AbortController(); fetch(`${apiUrl}/api/health`, { signal: controller.signal }).then(r => { if (!r.ok) throw new Error("API error"); return r.json(); }).then(() => setState("online")).catch(e => { if (e.name !== "AbortError") setState("offline"); }); return () => controller.abort(); }, []);
 return <main className="shell"><section className="card"><p className="eyebrow">Fiktivt utbildningsprojekt</p><h1>Warranty &amp; Goodwill Management</h1><p>Grundstrukturen för klienten är på plats. Funktionerna byggs stegvis utifrån projektets user stories.</p><div role="status" aria-live="polite"><span className={`dot ${state}`} />{state === "loading" ? "Kontrollerar API:t…" : state === "online" ? "API:t svarar." : "API:t är inte tillgängligt. Starta backend."}</div></section></main>;
}

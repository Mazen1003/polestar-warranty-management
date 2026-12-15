import { useState } from "react";
import CaseDetailsPage from "./CaseDetailsPage.jsx";
import CaseFormPage from "./CaseFormPage.jsx";
import CasesPage from "./CasesPage.jsx";

/** Växlar mellan ärendelistan, ärendedetaljerna och formuläret. */
export default function CaseViews({ token, user, onUnauthorized }) {
  const [view, setView] = useState({ name: "list" });
  const showList = () => setView({ name: "list" });
  const showDetails = (id, justSaved = false) => setView({ name: "details", id, justSaved });

  if (view.name === "form")
    return (
      <CaseFormPage
        token={token}
        draft={view.draft}
        onDone={(id) => showDetails(id, true)}
        onBack={() => (view.draft ? showDetails(view.draft.id) : showList())}
        onUnauthorized={onUnauthorized}
      />
    );

  if (view.name === "details")
    return (
      <CaseDetailsPage
        key={view.id}
        token={token}
        user={user}
        id={view.id}
        justSaved={view.justSaved}
        onEdit={(draft) => setView({ name: "form", draft })}
        onBack={showList}
        onUnauthorized={onUnauthorized}
      />
    );

  return (
    <CasesPage
      token={token}
      user={user}
      onCreate={() => setView({ name: "form" })}
      onOpen={(id) => showDetails(id)}
      onUnauthorized={onUnauthorized}
    />
  );
}

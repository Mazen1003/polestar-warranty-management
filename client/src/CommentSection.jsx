import { useEffect, useState } from "react";
import { addComment, getComments } from "./api.js";
import Field from "./Field.jsx";
import { formatAuthor, formatDateTime, isHandler, isTeamLeader } from "./format.js";

export default function CommentSection({ token, user, id, onUnauthorized }) {
  const [comments, setComments] = useState(null);
  const [errors, setErrors] = useState({});
  const [message, setMessage] = useState("");
  const [sending, setSending] = useState(false);

  useEffect(() => {
    let active = true;
    getComments(token, id)
      .then((result) => active && setComments(result))
      .catch((e) => {
        if (!active) return;
        if (e.status === 401) onUnauthorized();
        else setMessage("Kommentarerna kunde inte hämtas. Ladda om sidan och försök igen.");
      });
    return () => { active = false; };
  }, [token, id, onUnauthorized]);

  async function handleSubmit(event) {
    event.preventDefault();
    const form = event.currentTarget;
    const data = new FormData(form);
    setErrors({});
    setMessage("");
    setSending(true);
    try {
      setComments(await addComment(token, id, { message: data.get("comment"), isInternal: data.has("isInternal") }));
      form.reset();
    } catch (e) {
      if (e.status === 401) return onUnauthorized();
      if (e.status === 400) setErrors({ comment: e.fieldErrors.message });
      else setMessage("Kommentaren kunde inte skickas. Försök igen.");
    }
    setSending(false);
  }

  return (
    <section className="card details">
      <h2>Kommentarer</h2>
      {comments?.length === 0 && <p className="muted">Det finns inga kommentarer.</p>}
      {comments?.length > 0 && (
        <ul className="comments">
          {comments.map((c) => (
            <li key={c.id} className={c.isInternal ? "internal" : undefined}>
              {c.isInternal && <p><strong>Intern anteckning</strong></p>}
              <p className="text">{c.message}</p>
              <p className="muted">{formatAuthor(c)} • {formatDateTime(c.createdAt)}</p>
            </li>
          ))}
        </ul>
      )}
      {message && <p className="error" role="alert">{message}</p>}
      {!isTeamLeader(user) && (
        <form onSubmit={handleSubmit}>
          <Field name="comment" label="Ny kommentar" errors={errors}>{(props) => <textarea rows="3" {...props} />}</Field>
          {isHandler(user) && (
            <label className="checkbox">
              <input name="isInternal" type="checkbox" />
              Intern anteckning – visas inte för verkstaden
            </label>
          )}
          <div className="actions"><button type="submit" disabled={sending}>Skicka kommentar</button></div>
        </form>
      )}
    </section>
  );
}

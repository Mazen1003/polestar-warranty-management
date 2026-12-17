import Field from "./Field.jsx";

/** Formulär med ett textfält, för begäran om komplettering och för svaret på den. */
export default function MessageForm({ title, children, label, submitLabel, errors, disabled, onSubmit }) {
  function handleSubmit(event) {
    event.preventDefault();
    onSubmit(new FormData(event.currentTarget).get("message"));
  }

  return (
    <form className="card details" onSubmit={handleSubmit}>
      <h2>{title}</h2>
      {children}
      <Field name="message" label={label} errors={errors}>{(props) => <textarea rows="3" {...props} />}</Field>
      <div className="actions"><button type="submit" disabled={disabled}>{submitLabel}</button></div>
    </form>
  );
}

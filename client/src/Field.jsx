/** Etikett, fält och felmeddelande. Skicka en funktion som children för annat än input. */
export default function Field({ name, label, errors, children, ...inputProps }) {
  const error = errors[name]?.[0];
  const props = { id: name, name, "aria-invalid": Boolean(error), "aria-describedby": error ? `${name}-error` : undefined, ...inputProps };
  return (
    <div className="field">
      <label htmlFor={name}>{label}</label>
      {children ? children(props) : <input {...props} />}
      {error && <p id={`${name}-error`} className="error">{error}</p>}
    </div>
  );
}

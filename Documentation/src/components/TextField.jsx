export default function TextField({ helperText, defaultValue, label, onChange, name }) {
  const hintId = `${name}-hint`;

  return (
    <div className="docs-field">
      <label className="form-label" htmlFor={name}>{label}</label>
      <input
        className="form-control"
        id={name}
        name={name}
        dir={name === "persianTitle" ? "auto" : "ltr"}
        value={defaultValue ?? ""}
        aria-describedby={helperText ? hintId : undefined}
        onChange={(event) => onChange({ name, value: event.target.value })}
      />
      {helperText && <div className="form-text" id={hintId}>{helperText}</div>}
    </div>
  );
}

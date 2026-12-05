import { Link } from "react-router-dom";
import { useProject } from "../project";

export default function ProjectBrand() {
  const { name, title, institution } = useProject();

  return (
    <Link className="docs-brand" to="/">
      <span className="docs-brand-icon" aria-hidden="true">
        {institution.logo ? <img src={institution.logo} alt="" /> : <i className="bi bi-journal-code" />}
      </span>
      <span>
        <bdi>{name || title}</bdi>
        {institution.name && <small dir="auto">{institution.name}</small>}
      </span>
    </Link>
  );
}


import { Link } from "react-router-dom";

const CardComponent = ({ link, methods }) => (
  <Link to={link} className="docs-endpoint">
    <span className="docs-endpoint-main" dir="ltr">
      <span className="docs-methods">
        {methods.map((method) => (
          <span key={method} className={`docs-method docs-method--${method}`}>
            {method.toUpperCase()}
          </span>
        ))}
      </span>
      <code>{link}</code>
    </span>
    <span className="docs-endpoint-action">
      جزئیات <i className="bi bi-arrow-left" aria-hidden="true" />
    </span>
  </Link>
);

export default CardComponent;

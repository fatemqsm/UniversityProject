import { Link } from "react-router-dom";

const NotFound = () => (
  <section className="docs-state">
    <h1>صفحه پیدا نشد</h1>
    <p>این مسیر در مستندات سرویس فعلی وجود ندارد.</p>
    <Link to="/" className="btn btn-primary">بازگشت به فهرست سرویس‌ها</Link>
  </section>
);

export default NotFound;

import { useEffect, useMemo, useRef } from "react";
import { Link, useNavigate } from "react-router-dom";
import { connect } from "react-redux";

import { Typeahead } from "react-bootstrap-typeahead";
import "react-bootstrap-typeahead/css/Typeahead.css";

import * as actionType from "@store/actions";
import ChangeServiceData from "./change-service/ChangeService";

// ==============================|| LAYOUT ||============================== //

const documentationTitle = "سامانه مستندسازی API";

const Layout = ({ children, actions, data, requestStatus }) => {
  const navigate = useNavigate();
  const search = useRef(null);
  const paths = useMemo(
    () => Object.keys(requestStatus === "success" ? data.paths : {}),
    [data, requestStatus],
  );

  useEffect(() => {
    actions.getData();
  }, [actions]);

  return (
    <div className="docs-app" dir="rtl">
      <header className="docs-header">
        <nav className="docs-shell docs-nav" aria-label="ناوبری مستندات">
          <Link className="docs-brand" to="/">
            <span className="docs-brand-icon" aria-hidden="true">
              <i className="bi bi-braces" />
            </span>
            {documentationTitle}
          </Link>
          <div className="docs-nav-actions">
            <div className="docs-search">
              <i className="bi bi-search" aria-hidden="true" />
              <Typeahead
                ref={search}
                id="endpoint-search"
                minLength={1}
                options={paths}
                placeholder="جست‌وجوی مسیر API"
                emptyLabel="مسیر مطابقی پیدا نشد"
                paginationText="نمایش مسیرهای بیشتر"
                inputProps={{ "aria-label": "جست‌وجوی مسیر API", dir: "auto" }}
                renderMenuItemChildren={(path) => <code dir="ltr">{path}</code>}
                onChange={([path]) => {
                  if (path) {
                    navigate(path);
                    search.current?.clear();
                  }
                }}
              />
            </div>
            <ChangeServiceData />
          </div>
        </nav>
      </header>
      <main className="docs-shell docs-main">
        {requestStatus === "success" && children}
        {requestStatus === "error" && (
          <section className="docs-state" role="alert">
            <h1>مستندات دریافت نشد</h1>
            <p>نشانی سرویس را در تنظیمات بررسی کنید یا دوباره تلاش کنید.</p>
            <button
              type="button"
              className="btn btn-primary"
              onClick={actions.getData}
            >
              تلاش دوباره
            </button>
          </section>
        )}
        {requestStatus === "loading" && (
          <div className="docs-state" aria-live="polite">
            <span
              className="spinner-border spinner-border-sm"
              aria-hidden="true"
            />{" "}
            در حال دریافت مستندات
          </div>
        )}
      </main>
    </div>
  );
};

const mapStateToProps = (state) => {
  return {
    data: state.getData.data,
    requestStatus: state.getData.requestStatus,
  };
};

const mapDispatchToProps = (dispatch) => ({
  actions: {
    getData: () => {
      dispatch(actionType.getData());
    },
  },
});

export default connect(mapStateToProps, mapDispatchToProps)(Layout);

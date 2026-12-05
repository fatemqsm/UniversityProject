import { useState } from "react";
import { useProject } from "@/project";
import { createDocument, finishDocument } from "@hooks/pdfLayout";

export default function PdfDownload({ service, scope, renderDocument, variant = "primary", children }) {
  const project = useProject();
  const [status, setStatus] = useState("idle");

  async function handleDownload() {
    setStatus("loading");
    try {
      const pdf = await createDocument(project, service, scope);
      renderDocument(pdf);
      finishDocument(pdf, project, `${service.englishTitle || "API"}_${scope}.pdf`);
      setStatus("idle");
    } catch (error) {
      console.error("PDF export failed", error);
      setStatus("error");
    }
  }

  return (
    <div className="docs-download">
      <button className={`btn btn-${variant} btn-sm`} type="button" onClick={handleDownload} disabled={status === "loading"}>
        <i className="bi bi-download" aria-hidden="true" />
        {" "}{status === "loading" ? "در حال آماده‌سازی PDF" : children}
      </button>
      {status === "error" && <small className="docs-download-error" role="alert">فایل PDF آماده نشد. دوباره تلاش کنید.</small>}
    </div>
  );
}

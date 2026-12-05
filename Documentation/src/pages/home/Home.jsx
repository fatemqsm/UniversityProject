import { useProject } from "@/project";
import { connect } from "react-redux";
import { Accordion } from "@containers";
import getAllControllers from "@hooks/GetAllControllers";

const Home = ({ data }) => {
  const project = useProject();
  const { controllersObject, controllersList } = getAllControllers({ data });
  const endpointCount = Object.keys(data.paths).length;

  return (
    <>
      <section className="docs-hero" aria-labelledby="docs-title">
        <div>
          <h1 id="docs-title" dir="auto">{project.title || project.name}</h1>
          {project.description && <p dir="auto">{project.description}</p>}
        </div>
        <dl className="docs-stats">
          <div>
            <dt>گروه سرویس</dt>
            <dd>{controllersList.length.toLocaleString("fa-IR")}</dd>
          </div>
          <div>
            <dt>مسیر API</dt>
            <dd>{endpointCount.toLocaleString("fa-IR")}</dd>
          </div>
        </dl>
      </section>
      <section aria-labelledby="service-directory-title">
        <h2 className="docs-section-title" id="service-directory-title">فهرست سرویس‌ها</h2>
        {endpointCount > 0 ? (
          <Accordion controllers={controllersObject} controllersList={controllersList} />
        ) : (
          <p className="docs-state">در این سرویس هیچ مسیر API ثبت نشده است.</p>
        )}
      </section>
    </>
  );
};

export default connect((state) => ({ data: state.getData.data }))(Home);

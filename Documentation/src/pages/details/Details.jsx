import { Link, useLocation } from "react-router-dom";
import { connect } from "react-redux";
import getAllDataForDetailsPage from "@hooks/GetAllDataForDetailsPage";
import { useProject } from "@/project";
import GetDocument from "@containers/GetMethodDocument";
import SwaggerUI from "swagger-ui-react";
import "swagger-ui-react/swagger-ui.css";
import { getEndpointMethods } from "@services/httpMethods";

const Details = ({ data }) => {
  const project = useProject();
  const { pathname } = useLocation();

  const pathObject = getAllDataForDetailsPage({ data, pathname });
  const [method] = getEndpointMethods(pathObject);
  const mainInputClass =
    pathObject?.[method]?.requestBody?.content?.["application/json"]?.schema?.$ref;

  return (
    <article>
      <Link to="/" className="docs-back">
        <i className="bi bi-arrow-right" aria-hidden="true" /> فهرست سرویس‌ها
      </Link>
      <header className="docs-detail-header">
        <div>
          <h1>جزئیات مسیر API</h1>
          <code dir="ltr">{pathname}</code>
        </div>
        {pathObject?.[method]?.responses && (
          <GetDocument
            method={method}
            mainInputClass={mainInputClass}
            pathObject={pathObject}
            pathname={pathname}
          />
        )}
      </header>
      <div className="docs-swagger" dir="ltr">
        <SwaggerUI
          spec={{
            openapi: "3.0.1",
            info: {
              title: data.info?.title || project.name,
              version: data.info?.version || "",
            },
            paths: { [pathname]: { ...pathObject } },
            components: {
              schemas: { ...data.components?.schemas },
              securitySchemes: {
                Bearer: {
                  type: "apiKey",
                  description:
                    "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 1safsfsdfdfd\"",
                  name: "Authorization",
                  in: "header",
                },
              },
            },
          }}
        />
      </div>
    </article>
  );
};

const mapStateToProps = (state) => {
  return {
    data: state.getData.data,
  };
};

export default connect(mapStateToProps)(Details);

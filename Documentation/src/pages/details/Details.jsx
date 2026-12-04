import { useLocation } from "react-router-dom";
import { connect } from "react-redux";
import React, { useEffect, useState } from "react";
import getAllDataForDetailsPage from "@hooks/GetAllDataForDetailsPage";
import "jspdf-autotable";
import GetDocument from "@containers/GetMethodDocument";
import SwaggerUI from "swagger-ui-react";
import "swagger-ui-react/swagger-ui.css";
const Details = ({ data, key }) => {
  const { pathname } = useLocation();

  const [pathObject] = useState(getAllDataForDetailsPage({ data, pathname }));
  const [method, setMethod] = useState();
  const [mainInputClass, setMainInputClass] = useState({});

  useEffect(() => {
    if (!!pathObject?.post) {
      const ref =
        pathObject?.post?.requestBody?.content["application/json"]?.schema.$ref;
      setMainInputClass(ref);
      setMethod("post");
    } else {
      setMethod("get");
    }
  }, []);

  return (
    <React.Fragment key={key}>
      <GetDocument
        method={method}
        mainInputClass={mainInputClass}
        pathObject={pathObject}
        pathname={pathname}
      />
      <SwaggerUI
        spec={{
          openapi: "3.0.1",
          info: {
            title: "JWTToken_Auth_API",
            version: "v1",
          },
          paths: { [pathname]: { ...pathObject } },
          components: {
            schemas: { ...data.components.schemas },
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
    </React.Fragment>
  );
};

const mapStateToProps = (state) => {
  return {
    data: state.getData.data,
  };
};

export default connect(mapStateToProps)(Details);

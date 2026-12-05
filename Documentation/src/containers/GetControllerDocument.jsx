import { useState } from "react";
import { connect } from "react-redux";
import "jspdf-autotable";
import jsPDF from "jspdf";

// project imports
import { generateIndex, generateCover, generatePdf } from "@hooks/GeneratePdf";
import * as actionType from "@store/actions";
import { Button } from "@components";
import { getEndpointMethods } from "@services/httpMethods";

const GetMethodDocument = ({ data, openApiData, controller, controllers }) => {
  const [allClassesRef, setAllClassesRef] = useState([]);

  const handleGeneratePdf = () => {
    const pdf = new jsPDF("p", "mm", "a4");
    generateCover({ pdf, persianTitle: openApiData.persianTitle });
    let indexList = [];
    const setIndexList = (data) => {
      indexList = [...indexList, data];
    };
    for (const [pathname, pathObject] of Object.entries(
      controllers[controller],
    )) {
      const [method] = getEndpointMethods(pathObject);
      if (!pathObject[method]?.responses) continue;

      const mainInputClass =
        pathObject[method].requestBody?.content?.["application/json"]?.schema
          ?.$ref;
      generatePdf({
        pdf,
        data,
        openApiData,
        method,
        mainInputClass,
        pathObject,
        pathname,
        allClassesRef,
        setAllClassesRef,
        controllerName: controller,
        setIndexList,
        indexList,
      });
    }
    generateIndex({ pdf, indexList });
    pdf.save(`${openApiData?.englishTitle}_${controller}.pdf`);
  };

  return (
    <Button variant="outline-primary" size="sm" onClick={handleGeneratePdf}>
      <i className="bi bi-download" aria-hidden="true" />
      دریافت مستند
    </Button>
  );
};

const mapStateToProps = (state) => {
  return {
    data: state.getData.data,
    loading: state.getLoading.loading,
    openApiData: state.getOpenApiData,
  };
};

const mapDispatchToProps = (dispatch) => ({
  actions: {
    getData: () => {
      dispatch(actionType.getData());
    },
    getLoading: () => {
      dispatch(actionType.getLoading());
    },
  },
});

export default connect(mapStateToProps, mapDispatchToProps)(GetMethodDocument);

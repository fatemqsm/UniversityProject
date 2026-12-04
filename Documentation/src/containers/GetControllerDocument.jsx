import { useState } from "react";
import { connect } from "react-redux";
import "jspdf-autotable";
import jsPDF from "jspdf";

// project imports
import { generateIndex, generateCover, generatePdf } from "@hooks/GeneratePdf";
import * as actionType from "@store/actions";
import { Button } from "@components";

const GetMethodDocument = ({ data, openApiData, controller, controllers }) => {
  const [allClassesRef, setAllClassesRef] = useState([]);

  const handleGeneratePdf = () => {
    const pdf = new jsPDF("p", "mm", "a4");
    generateCover({ pdf, persianTitle: openApiData.persianTitle });
    let indexList = [];
    const setIndexList = (data) => {
      indexList = [...indexList, data];
    };
    Object.entries(controllers[controller]).map((service) => {
      const pathObject = service[1];
      const pathname = service[0];
      const mainInputClass =
        pathObject?.post?.requestBody?.content["application/json"]?.schema.$ref;
      const method = !!service[1]?.post ? "post" : "get";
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
    });
    generateIndex({ pdf, indexList });
    pdf.save(`${openApiData?.englishTitle}_${controller}.pdf`);
  };

  return (
    <Button variant="primary" size="sm" onClick={handleGeneratePdf}>
      ذخیره مستند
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

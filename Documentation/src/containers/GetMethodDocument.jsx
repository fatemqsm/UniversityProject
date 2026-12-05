import { useState } from "react";
import { connect } from "react-redux";
import "jspdf-autotable";
import jsPDF from "jspdf";

// project imports
import { generateCover, generatePdf } from "@hooks/GeneratePdf";
import { Button } from "@components";
import * as actionType from "@store/actions";

const GetDocument = ({
  data,
  openApiData,
  loading,
  actions: { getLoading },
  method,
  mainInputClass,
  pathObject,
  pathname,
}) => {
  const [allClassesRef, setAllClassesRef] = useState([]);

  const handleGeneratePdf = () => {
    const pdf = new jsPDF("p", "mm", "a4");
    generateCover({ pdf, persianTitle: openApiData.persianTitle });
    generatePdf({
      pdf,
      data,
      openApiData,
      actions: { getLoading },
      method,
      mainInputClass,
      pathObject,
      pathname,
      allClassesRef,
      setAllClassesRef,
    });
    pdf.save(`${openApiData?.englishTitle}${pathname}.pdf`);
  };

  return (
    <div className="d-grid ">
      <Button
        variant="primary"
        size="sm"
        onClick={handleGeneratePdf}
        loading={loading}
      >
        <i className="bi bi-download" aria-hidden="true" /> دریافت PDF
      </Button>
    </div>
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
    getLoading: () => {
      dispatch(actionType.getLoading());
    },
  },
});

export default connect(mapStateToProps, mapDispatchToProps)(GetDocument);

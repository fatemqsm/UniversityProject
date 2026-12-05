import { connect } from "react-redux";
import { generatePdf } from "@hooks/GeneratePdf";
import PdfDownload from "@components/PdfDownload";

const GetMethodDocument = ({ data, openApiData, method, mainInputClass, pathObject, pathname }) => (
  <PdfDownload
    service={openApiData}
    scope={pathname}
    renderDocument={(pdf) => generatePdf({ pdf, data, openApiData, method, mainInputClass, pathObject, pathname })}
  >
    دریافت PDF
  </PdfDownload>
);

export default connect((state) => ({
  data: state.getData.data,
  openApiData: state.getOpenApiData,
}))(GetMethodDocument);

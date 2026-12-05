import { connect } from "react-redux";
import { generatePdf } from "@hooks/GeneratePdf";
import { printIndex } from "@hooks/pdfLayout";
import PdfDownload from "@components/PdfDownload";
import { getEndpointMethods } from "@services/httpMethods";

function GetControllerDocument({ data, openApiData, controller, controllers }) {
  function renderDocument(pdf) {
    const index = [];
    for (const [pathname, pathObject] of Object.entries(controllers[controller])) {
      const [method] = getEndpointMethods(pathObject);
      if (!pathObject[method]?.responses) continue;
      const mainInputClass = pathObject[method].requestBody?.content?.["application/json"]?.schema?.$ref;
      index.push(generatePdf({
        pdf, data, openApiData, method, mainInputClass, pathObject, pathname, controllerName: controller,
      }));
    }
    printIndex(pdf, index);
  }

  return (
    <PdfDownload service={openApiData} scope={controller} renderDocument={renderDocument} variant="outline-primary">
      دریافت مستند
    </PdfDownload>
  );
}

export default connect((state) => ({
  data: state.getData.data,
  openApiData: state.getOpenApiData,
}))(GetControllerDocument);

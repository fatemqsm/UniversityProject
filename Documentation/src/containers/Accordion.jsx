import { Accordion } from "react-bootstrap";
import { Card } from "@components";
import { GetControllerDocument } from "@containers";

const httpMethods = ["get", "post", "put", "patch", "delete", "head", "options", "trace"];

const AccordionComponent = ({ controllers, controllersList }) => (
  <Accordion className="docs-directory" defaultActiveKey={controllersList[0]}>
    {controllersList.map((controller) => {
      const services = Object.entries(controllers[controller]);

      return (
        <Accordion.Item eventKey={controller} key={controller}>
          <div className="docs-group-header">
            <Accordion.Header>
              <i className="bi bi-folder2" aria-hidden="true" />
              <bdi>{controller}</bdi>
              <span className="docs-group-count">{services.length.toLocaleString("fa-IR")} مسیر</span>
            </Accordion.Header>
            <GetControllerDocument controller={controller} controllers={controllers} />
          </div>
          <Accordion.Body>
            {services.map(([path, operations]) => (
              <Card
                key={path}
                link={path}
                methods={httpMethods.filter((method) => operations[method])}
              />
            ))}
          </Accordion.Body>
        </Accordion.Item>
      );
    })}
  </Accordion>
);

export default AccordionComponent;

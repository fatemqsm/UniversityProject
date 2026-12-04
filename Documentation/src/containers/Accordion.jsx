import { Accordion } from "react-bootstrap";

// project imports
import { Card } from "@components";
import { GetControllerDocument } from "@containers";

const AccordionComponent = ({ controllers = {}, controllersList = [] }) => {
  return (
    <>
      <Accordion defaultActiveKey="0" flush>
        {controllersList.map((controller, index) => (
          <Accordion.Item eventKey={index} key={index}>
            <Accordion.Header>
              <span className="accordion__header">
                <span>{controller}</span>
                <GetControllerDocument
                  controller={controller}
                  controllers={controllers}
                />
              </span>
            </Accordion.Header>
            <Accordion.Body>
              {Object.entries(controllers[controller]).map((service, index) => (
                <Card
                  key={index}
                  method={Object.entries(service[1])[0][0]}
                  link={service[0]}
                />
              ))}
            </Accordion.Body>
          </Accordion.Item>
        ))}
      </Accordion>
    </>
  );
};
export default AccordionComponent;

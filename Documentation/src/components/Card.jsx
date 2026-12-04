import { Card, Col, Row } from "react-bootstrap";
import { Link } from "react-router-dom";

// project imports
import { Button, VerticalSpace } from "@components";
import React from "react";

const CardComponent = ({ link, method }) => {
  const methodEnum = {
    get: "get",
    post: "post",
  };
  return (
    <>
      <Card
        key={method === methodEnum.post ? "Secondary" : "Primary"}
        border={method === methodEnum.post ? "success" : "primary"}
      >
        <Card.Body>
          <Row xs={24} md={12}>
            <Col className="home__card__details-pathname">{link}</Col>
            <Col>
              <Link to={link} className="home__card__details-btn">
                <Button
                  variant={
                    method === methodEnum.post
                      ? "outline-success"
                      : "outline-primary"
                  }
                  size="sm"
                >
                  جزئیات
                </Button>
              </Link>
            </Col>
          </Row>
        </Card.Body>
      </Card>
      <VerticalSpace />
    </>
  );
};

export default CardComponent;

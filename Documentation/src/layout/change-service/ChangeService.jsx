import { useState } from "react";
import "jspdf-autotable";

// project imports
import { Button } from "@components";
import GetNewData from "@layout/change-service/GetNewData";

// ==============================|| BUTTON OF CHANGING ENDPOINT OF SEIVICE ||============================== //

const ChangeServiceData = () => {
  const [isModalOpen, setIsModalOpen] = useState(false);

  const handleShowModal = () => {
    setIsModalOpen(true);
  };

  return (
    <>
      <Button variant="outline-primary" size="sm" onClick={handleShowModal}>
        <i className="bi bi-sliders" aria-hidden="true" /> تغییر سرویس
      </Button>
      {isModalOpen && (
        <GetNewData isModalOpen={isModalOpen} setIsModalOpen={setIsModalOpen} />
      )}
    </>
  );
};

export default ChangeServiceData;

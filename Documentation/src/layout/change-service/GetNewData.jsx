import { useEffect } from "react";
import { connect } from "react-redux";
import { Modal } from "react-bootstrap";

// project imports
import { Button, TextField } from "@components";
import * as actionType from "@store/actions";
import UseNewData from "@hooks/useFormData";

// ==============================|| MODAL OF CHANGING ENDPOINT OF SEIVICE ||============================== //

const ChangeServiceData = ({
  isModalOpen,
  setIsModalOpen,
  actions,
  openApiData,
}) => {
  const [newData, setNewData, handleChangeData] = UseNewData();

  const handleClose = () => {
    setIsModalOpen(false);
  };

  const handleSave = async () => {
    actions.getOpenApiData(newData);
    await actions.getData();
    handleClose();
  };

  useEffect(() => {
    setNewData({
      endpoint: openApiData?.endpoint,
      persianTitle: openApiData?.persianTitle,
      englishTitle: openApiData?.englishTitle,
    });
  }, [openApiData, setNewData]);

  return (
    <Modal
      show={isModalOpen}
      onHide={handleClose}
      animation={false}
      centered
      dir="rtl"
      className="docs-service-modal"
      aria-labelledby="change-service-title"
    >
      <Modal.Header closeButton closeLabel="بستن">
        <Modal.Title id="change-service-title">تغییر سرویس</Modal.Title>
      </Modal.Header>
      <Modal.Body>
        <form className="docs-service-form" id="service-settings" onSubmit={(event) => {
          event.preventDefault();
          handleSave();
        }}>
          <TextField
            label="نشانی سرویس"
            defaultValue={newData?.endpoint}
            helperText="نشانی پایهٔ سرویس، مانند https://example.com/"
            onChange={handleChangeData}
            name="endpoint"
          />
          <TextField
            label="عنوان فارسی"
            defaultValue={newData?.persianTitle}
            helperText="عنوان سرویس در راهنمای فارسی"
            onChange={handleChangeData}
            name="persianTitle"
          />
          <TextField
            label="عنوان انگلیسی"
            defaultValue={newData?.englishTitle}
            helperText="عنوان سرویس برای نام فایل PDF"
            onChange={handleChangeData}
            name="englishTitle"
          />
        </form>
      </Modal.Body>
      <Modal.Footer>
        <Button size="sm" variant="secondary" onClick={handleClose}>
          بستن
        </Button>
        <button className="btn btn-primary" type="submit" form="service-settings">
          ذخیره تغییرات
        </button>
      </Modal.Footer>
    </Modal>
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
    getOpenApiData: (payload) => {
      dispatch(actionType.getOpenApiData(payload));
    },
  },
});

export default connect(mapStateToProps, mapDispatchToProps)(ChangeServiceData);

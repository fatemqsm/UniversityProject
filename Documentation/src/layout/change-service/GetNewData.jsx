import * as React from "react";
import { useEffect } from "react";
import { connect } from "react-redux";
import "jspdf-autotable";
import Box from "@mui/material/Box";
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
  }, []);

  return (
    <Modal show={isModalOpen} onHide={handleClose}>
      <Modal.Header closeButton>
        <Modal.Title>تغییر سرویس</Modal.Title>
      </Modal.Header>
      <Modal.Body>
        <Box
          component="form"
          sx={{
            "& .MuiTextField-root": { m: 1, width: "100%" },
          }}
          noValidate
          autoComplete="off"
        >
          <TextField
            label="endpoint"
            defaultValue={newData?.endpoint}
            helperText="endpoint سرویس ها (مانند: http://172.16.229.32/)"
            onChange={handleChangeData}
            name="endpoint"
          />
          <TextField
            label="عنوان فارسی"
            defaultValue={newData?.persianTitle}
            helperText=" (مانند: سامانه جامع تجارت پروژه گمرک)"
            onChange={handleChangeData}
            name="persianTitle"
          />
          <TextField
            label="عنوان انگلیسی"
            defaultValue={newData?.englishTitle}
            helperText="(مانند: NTSW_Customs)"
            onChange={handleChangeData}
            name="englishTitle"
          />
        </Box>
      </Modal.Body>
      <Modal.Footer>
        <Button size="sm" variant="secondary" onClick={handleClose}>
          بستن
        </Button>
        <Button size="sm" variant="primary" onClick={handleSave}>
          ذخیره تغییرات
        </Button>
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

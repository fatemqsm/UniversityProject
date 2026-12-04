import { connect } from "react-redux";
import * as actionType from "@store/actions/index";
import { Accordion } from "@containers";
import { useEffect, useState } from "react";
import getAllControllers from "@hooks/GetAllControllers";

let Home = ({ data }) => {
  const [controllers, setControllers] = useState();
  const [controllersList, setControllersList] = useState();
  useEffect(() => {
    const { controllersObject, controllersList } = getAllControllers({ data });
    setControllers(controllersObject);
    setControllersList(controllersList);
  }, []);
  return (
    <Accordion controllers={controllers} controllersList={controllersList} />
  );
};
const mapStateToProps = (state) => {
  return {
    data: state.getData.data,
    loading: state.getLoading.loading,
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

export default connect(mapStateToProps, mapDispatchToProps)(Home);

import * as actionType from "@store/actions/actionTypes";

const initialState = {
  data: {},
  requestStatus: "loading",
};
const getData = (state = initialState, action) => {
  switch (action.type) {
    case actionType.GET_DATA:
      return { ...state, requestStatus: "loading" };
    case actionType.GET_DATA_FAILED:
      return { ...state, requestStatus: "error" };
    case actionType.GOT_DATA: {
      return {
        ...state,
        data: action.payload,
        requestStatus: "success",
      };
    }
    default: {
      return state;
    }
  }
};

export default getData;

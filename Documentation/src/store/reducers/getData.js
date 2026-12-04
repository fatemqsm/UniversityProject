import * as actionType from "@store/actions/actionTypes";

const initialState = {
  data: {},
};
const getData = (state = initialState, action) => {
  switch (action.type) {
    case actionType.GOT_DATA: {
      return {
        ...state,
        data: action.payload,
      };
    }
    default: {
      return { ...state };
    }
  }
};

export default getData;

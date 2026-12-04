import * as actionType from "@/store/actions/actionTypes";

const initialState = {
  loading: false,
};
const getLoading = (state = initialState, action) => {
  switch (action.type) {
    case actionType.GOT_LOADING: {
      return {
        ...state,
        loading: action.payload,
      };
    }
    default: {
      return { ...state };
    }
  }
};
export default getLoading;

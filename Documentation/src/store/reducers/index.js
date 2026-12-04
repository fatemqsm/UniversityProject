import { combineReducers } from "redux";

import getData from "@store/reducers/getData";
import getLoading from "@store/reducers/getLoading";
import getOpenApiData from "@store/reducers/getOpenApiData";

export default combineReducers({
  getData,
  getLoading,
  getOpenApiData,
});

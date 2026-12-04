import * as actionType from "@/store/actions/actionTypes";
import Cookies from "js-cookie";
const openApiData = Cookies.get("Open-Api-Data");
const obj = !!openApiData ? JSON.parse(openApiData) : {};

const initialState = {
  endpoint: obj.endpoint || "http://172.16.229.32/",
  persianTitle: obj.persianTitle || "سامانه جامع تجارت پروژه گمرک",
  englishTitle: obj.englishTitle || "NTSW_Customs",
  controlerIndex: obj.controlerIndex || 2,
};

const getOpenApiData = (state = initialState, action) => {
  switch (action.type) {
    case actionType.GOT_OPEN_API_DATA: {
      return {
        ...state,
        test: action?.payload,
        endpoint: action?.payload?.endpoint,
        persianTitle: action?.payload?.persianTitle,
        englishTitle: action?.payload?.englishTitle,
        controlerIndex: action?.payload?.controlerIndex,
      };
    }
    default: {
      return { ...state };
    }
  }
};
export default getOpenApiData;

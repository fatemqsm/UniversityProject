import Cookies from "js-cookie";
import {
  GET_DATA,
  GET_LOADING,
  GET_OPEN_API_DATA,
} from "@/store/actions/actionTypes";

export const getData = () => {
  return {
    type: GET_DATA,
  };
};

export const getLoading = (loading) => {
  return {
    type: GET_LOADING,
    payload: loading,
  };
};

export const getOpenApiData = (data = {}) => {
  Cookies.set("Open-Api-Data", JSON.stringify(data));
  return {
    type: GET_OPEN_API_DATA,
    payload: data,
  };
};

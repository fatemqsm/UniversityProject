import axios from "axios";
import * as actionType from "@store/actions";
import { store } from "@store/store";

const apiInstance = axios.create({});

apiInstance.interceptors.request.use(
  (config) => {
    store.dispatch(actionType.getLoading(true));
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

apiInstance.interceptors.response.use(
  async (response) => {
    store.dispatch(actionType.getLoading(false));
    return response;
  },
  async (error) => {
    store.dispatch(actionType.getLoading(false));
    return error;
  }
);

export default {
  api: apiInstance,
};

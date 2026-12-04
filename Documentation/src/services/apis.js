import httpClient from "@services/http-client";
import Cookies from "js-cookie";

const baseURL = () => {
  const openApiData = Cookies.get("Open-Api-Data");
  const obj = !!openApiData ? JSON.parse(openApiData) : {};
  return obj?.endpoint || `${process.env.REACT_APP_API_ENDPOINT}`;
};

class Api {
  static async getData() {
    let response;
    console.log(baseURL());
    await httpClient.api
      .get(`${baseURL()}Swagger/v1/swagger.json`)
      .then((res) => {
        response = res?.data;
      });
    return response;
  }
}

export default Api;

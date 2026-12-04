import { put, takeEvery } from "redux-saga/effects";
import * as actionType from "@store/actions/actionTypes";

export default function* getOpenApiDataSaga() {
  yield takeEvery(actionType.GET_OPEN_API_DATA, getOpenApiData);
}

function* getOpenApiData(action) {
  try {
    yield put({ type: actionType.GOT_OPEN_API_DATA, payload: action?.payload });
  } catch (err) {
    console.log(err);
  }
}

import { put, call, takeLatest } from "redux-saga/effects";
import * as actionType from "@store/actions/actionTypes";
import Api from "@services/apis";

export default function* getDataSaga() {
  yield takeLatest(actionType.GET_DATA, fetchData);
}

function* fetchData() {
  try {
    const postResponse = yield call(Api.getData);
    if (postResponse?.paths && typeof postResponse.paths === "object") {
      yield put({ type: actionType.GOT_DATA, payload: postResponse });
    } else {
      yield put({ type: actionType.GET_DATA_FAILED });
    }
  } catch (err) {
    yield put({ type: actionType.GET_DATA_FAILED });
  }
}

import { put, call, takeEvery } from "redux-saga/effects";
import * as actionType from "@store/actions/actionTypes";
import Api from "@services/apis";

export default function* getDataSaga() {
  yield takeEvery(actionType.GET_DATA, fetchData);
}

function* fetchData() {
  try {
    const postResponse = yield call(Api.getData);
    yield put({ type: actionType.GOT_DATA, payload: postResponse });
  } catch (err) {
    console.log(err);
  }
}

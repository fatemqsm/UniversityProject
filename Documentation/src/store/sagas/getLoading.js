import { put, takeEvery } from "redux-saga/effects";
import * as actionType from "@store/actions/actionTypes";

export default function* getLoadingSaga() {
  yield takeEvery(actionType.GET_LOADING, getLoading);
}

function* getLoading(action) {
  try {
    yield put({ type: actionType.GOT_LOADING, payload: action?.payload });
  } catch (err) {
    console.log(err);
  }
}

import axios from "axios";
import { Dispatch } from "@reduxjs/toolkit";

export const loadUser = () => async (dispatch: Dispatch) => {
  try {
    dispatch({
      type: "LoadUserRequest",
    });
    const { data } = await axios.get(
      process.env.NEXT_PUBLIC_BASE_API_URL + "/users/getuser",
      {
        withCredentials: true,
      }
    );
    dispatch({
      type: "LoadUserSuccess",
      payload: data.user,
    });
  } catch (error: unknown) {
    if (axios.isAxiosError(error)) {
      dispatch({
        type: "LoadUserFail",
        payload: error.response?.data.message || "An error occurred",
      });
    } else {
      dispatch({
        type: "LoadUserFail",
        payload: "An unknown error occurred",
      });
    }
  }
};

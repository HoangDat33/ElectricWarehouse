import { createReducer, createAction, PayloadAction } from "@reduxjs/toolkit";

interface User {
  id: string;
  first_name: string;
  last_name: string;
  email: string;
  phone: string;
}

interface UserState {
  isAuthenticated: boolean;
  loading: boolean;
  user: User | null;
  error: string | null;
}

// Định nghĩa các action với createAction
const loadUserRequest = createAction("LoadUserRequest");
const loadUserSuccess = createAction<User>("LoadUserSuccess");
const loadUserFail = createAction<string>("LoadUserFail");

const initialState: UserState = {
  isAuthenticated: false,
  loading: false,
  user: null,
  error: null,
};

// Sử dụng createReducer
const userReducer = createReducer(initialState, (builder) => {
  builder
    .addCase(loadUserRequest, (state) => {
      state.loading = true;
    })
    .addCase(loadUserSuccess, (state, action: PayloadAction<User>) => {
      state.isAuthenticated = true;
      state.loading = false;
      state.user = action.payload;
    })
    .addCase(loadUserFail, (state, action: PayloadAction<string>) => {
      state.loading = false;
      state.error = action.payload;
      state.isAuthenticated = false;
      state.user = null;
    });
});

export { loadUserRequest, loadUserSuccess, loadUserFail };
export default userReducer;

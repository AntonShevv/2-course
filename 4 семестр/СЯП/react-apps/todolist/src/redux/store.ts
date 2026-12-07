import { createStore } from 'redux';
import todoListReducer from './reducers';

const store = createStore(todoListReducer);

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;

export default store;
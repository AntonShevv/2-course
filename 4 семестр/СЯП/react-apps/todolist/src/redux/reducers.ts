import { TodoListAction, ADD_TODO, TOGGLE_TODO, EDIT_TODO, DELETE_TODO, Todo } from "./types";

const initialState: Todo[] = [];

let nextId = 1;

const todoListReducer = (state: Todo[] = initialState, action: TodoListAction): Todo[] => {
  switch (action.type) {
    case ADD_TODO:
      return [
        ...state,
        {
          id: nextId++,
          name: action.payload,
          isDone: false,
        },
      ];

    case TOGGLE_TODO:
      return state.map((todo) =>
        todo.id === action.payload
          ? { ...todo, isDone: !todo.isDone }
          : todo
      );

    case EDIT_TODO:
      return state.map((todo) =>
        todo.id === action.payload.id
          ? { ...todo, name: action.payload.newName }
          : todo
      );

    case DELETE_TODO:
      return state.filter((todo) => todo.id !== action.payload);

    default:
      return state;
  }
};

export default todoListReducer;
export const ADD_TODO = 'ADD_TODO';
export const TOGGLE_TODO = 'TOGGLE_TODO';
export const EDIT_TODO = 'EDIT_TODO';
export const DELETE_TODO = 'DELETE_TODO';

export interface Todo {
  id: number;
  name: string;
  isDone: boolean;
}

export type AddAction = {
  type: typeof ADD_TODO;
  payload: string;
};

export type ToggleAction = {
  type: typeof TOGGLE_TODO;
  payload: number; 
};

export type EditAction = {
  type: typeof EDIT_TODO;
  payload: {
    id: number;
    newName: string;
  };
};

export type DeleteAction = {
  type: typeof DELETE_TODO;
  payload: number;
};

export type TodoListAction = AddAction | ToggleAction | EditAction | DeleteAction;
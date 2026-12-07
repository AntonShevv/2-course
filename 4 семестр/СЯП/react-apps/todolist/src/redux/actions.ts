import {ADD_TODO, TOGGLE_TODO, EDIT_TODO, DELETE_TODO } from "./types";
import {AddAction, ToggleAction, EditAction, DeleteAction} from "./types";

export const addtodo = (name:string): AddAction => {
    return (
        {
            type: ADD_TODO,
            payload: name
        }
    );
};

export const toggletodo = (id:number): ToggleAction => {
    return (
        {
            type: TOGGLE_TODO,
            payload: id
        }
    );
};

export const edittodo = (payload: { id: number; newName: string }): EditAction => {
    return (
        {
            type: EDIT_TODO,
            payload
        }
    );
};

export const deletetodo = (id:number): DeleteAction => {
    return (
        {
            type: DELETE_TODO,
            payload: id
        }
    );
};
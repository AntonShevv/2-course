export const INCREMENT: string = 'INCREMENT';
export const DECREMENT: string = 'DECREMENT';
export const RESET: string = 'RESET';

export type IncrementAction = {
    type: typeof INCREMENT;
};

export type DecrementAction = {
    type: typeof DECREMENT;
};

export type ResetAction = {
    type: typeof RESET;
};

export type CounterAction = IncrementAction | DecrementAction | ResetAction;

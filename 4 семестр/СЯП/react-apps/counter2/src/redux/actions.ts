import { INCREMENT, DECREMENT, RESET } from "./types";
import { IncrementAction, DecrementAction, ResetAction } from "./types";

export const increment = (): IncrementAction => (
  {
    type: INCREMENT
  }
);

export const decrement = (): DecrementAction => (
  {
    type: DECREMENT
  }
);

export const reset = (): ResetAction => (
  {
    type: RESET
  }
);
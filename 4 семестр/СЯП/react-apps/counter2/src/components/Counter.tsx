import Button from './Button';
import { useSelector, useDispatch } from 'react-redux';
import { increment, decrement, reset } from '../redux/actions';
import { RootState } from '../redux/store';

function Counter()  {
  const dispatch = useDispatch();
  const count = useSelector((state: RootState) => state.count);
  
  const handleInc = (): void => {
    dispatch(increment());
  };

  const handleDec = (): void => {
    dispatch(decrement());
  };

  const handleReset = (): void => {
    dispatch(reset());
  };

  return (
    <div className="border border-blue-500 p-[10px]">
      <p id="count" className="m-[5px] p-[10px] text-green-500">{count}</p>
      <Button title="inc" callback={handleInc} />
      <Button title="dec" callback={handleDec} />
      <Button title="reset" callback={handleReset} />
    </div>
  );
};

export default Counter;
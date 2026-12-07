import React, { useState } from 'react';
import Task from './components/Task';
import { useDispatch, useSelector } from 'react-redux';
import { RootState, AppDispatch } from './redux/store';
import { addtodo, toggletodo, edittodo, deletetodo } from './redux/actions';

function App() {
  const [newTaskName, setNewTaskName] = useState('');
  const [currentId, setCurrentId] = useState<number | null>(null);
  const dispatch: AppDispatch = useDispatch();
  const todos = useSelector((state: RootState) => state);


  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
    if (newTaskName.trim() === '') return;

    if (currentId !== null) {
      dispatch(edittodo({ id: currentId, newName: newTaskName }));
      setCurrentId(null);
    } else {
      dispatch(addtodo(newTaskName));
    }
    setNewTaskName('');
  };

  return (
    <div className="max-w-md mx-auto p-4">
      <h1 className="text-xl font-bold mb-4">Список дел</h1>
      
      <form onSubmit={handleSubmit} className="mb-4">
        <div className="flex gap-2">
          <input
            type="text"
            value={newTaskName}
            onChange={(e) => setNewTaskName(e.target.value)}
            placeholder="Новая задача"
            className="flex-1 border p-2 rounded"
          />
          <button 
            type="submit"
            className="bg-green-500 text-white p-2 rounded"
          >
            {currentId !== null ? 'Сохранить' : 'Добавить'}
          </button>
        </div>
      </form>

      <ul className="space-y-2">
        {
          todos.map((todo) => (
            <Task
              key={todo.id}
              id={todo.id}
              name={todo.name}
              isDone={todo.isDone}
              onDelete={() => dispatch(deletetodo(todo.id))}
              onUpdate={() => {
                setCurrentId(todo.id);
                setNewTaskName(todo.name);
              }}
              onDone={() => dispatch(toggletodo(todo.id))}
            />
          ))
        }
      </ul>
    </div>
  );
}

export default App;

// 8
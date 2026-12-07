import React from 'react';
import { Todo } from '../redux/todosSlice';

interface TaskProps extends Todo {
  onDelete: () => void;
  onUpdate: () => void;
  onDone: () => void;
}

const Task = ({ name, isDone, onDelete, onUpdate, onDone } : TaskProps) => {
  return (
    <li className="p-4 hover:bg-gray-50 transition-colors">
      <div className="flex items-center justify-between">
        <div className="flex items-center space-x-4">
          <input
            type="checkbox"
            checked={isDone}
            onChange={onDone}
            className="h-5 w-5 text-blue-500 rounded focus:ring-blue-400"
          />
          <span className={`${isDone ? 'line-through text-gray-400' : 'text-gray-800'}`}>
            {name}
          </span>
        </div>
        <div className="flex space-x-2">
          <button
            onClick={onUpdate}
            className="px-3 py-1 bg-yellow-500 text-white rounded hover:bg-yellow-600 transition-colors text-sm"
          >
            Редактировать
          </button>
          <button
            onClick={onDelete}
            className="px-3 py-1 bg-red-500 text-white rounded hover:bg-red-600 transition-colors text-sm"
          >
            Удалить
          </button>
        </div>
      </div>
    </li>
  );
};

export default Task;
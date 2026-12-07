import React, { useState } from 'react';
import { NewPost } from '../features/posts/postsAPI';
import { useAppDispatch } from '../app/store';
import { addPostAsync, updatePostAsync } from '../features/posts/postsSlice';

interface PostFormProps {
  existingPost?: { id: number; title: string; body: string };
  onCancel?: () => void;
  isEditing?: boolean;
}

const PostForm = ({ existingPost, onCancel, isEditing = false } : PostFormProps) => {
  const [title, setTitle] = useState(existingPost?.title || '');
  const [body, setBody] = useState(existingPost?.body || '');
  const dispatch = useAppDispatch();

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    const postData: NewPost = { title, body, userId: 1 };

    if (isEditing && existingPost) {
      dispatch(updatePostAsync({ ...postData, id: existingPost.id }));
    } else {
      dispatch(addPostAsync(postData));
    }

    setTitle('');
    setBody('');
    onCancel?.();
  };

  return (
    <form onSubmit={handleSubmit} className="space-y-4">
      <div>
        <label htmlFor="title" className="block text-sm font-medium text-gray-700 mb-1">
          Название
        </label>
        <input
          type="text"
          id="title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          className="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500"
          required
        />
      </div>
      
      <div>
        <label htmlFor="body" className="block text-sm font-medium text-gray-700 mb-1">
          Текст поста
        </label>
        <textarea
          id="body"
          rows={4}
          value={body}
          onChange={(e) => setBody(e.target.value)}
          className="w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-blue-500 focus:border-blue-500"
          required
        />
      </div>
      
      <div className="flex space-x-2">
        <button
          type="submit"
          className="px-4 py-2 bg-blue-500 text-white rounded-md hover:bg-blue-600"
        >
          {isEditing ? 'Сохранить' : 'Добавить пост'}
        </button>
        
        {isEditing && (
          <button
            type="button"
            onClick={onCancel}
            className="px-4 py-2 bg-gray-500 text-white rounded-md hover:bg-gray-600"
          >
            Отмена
          </button>
        )}
      </div>
    </form>
  );
};

export default PostForm;
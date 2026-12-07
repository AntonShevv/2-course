import React, { useState } from 'react';
import { Post } from '../features/posts/postsAPI';
import { useAppDispatch } from '../app/store';
import { deletePostAsync } from '../features/posts/postsSlice';
import PostForm from './PostForm';

interface PostItemProps {
  post: Post;
}

const PostItem = ({ post } : PostItemProps) => {
  const [isEditing, setIsEditing] = useState(false);
  const dispatch = useAppDispatch();

  const handleDelete = () => {
    if (window.confirm('Точно удалить?')) {
      dispatch(deletePostAsync(post.id));
    }
  };

  if (isEditing) {
    return (
      <div className="bg-white p-4 rounded-lg shadow-md mb-4">
        <PostForm
          existingPost={post}
          onCancel={() => setIsEditing(false)}
          isEditing={true}
        />
      </div>
    );
  }

  return (
    <div className="bg-white p-4 rounded-lg shadow-md mb-4">
      <h3 className="text-lg font-medium text-gray-800 mb-2">{post.title}</h3>
      <p className="text-gray-600 mb-4">{post.body}</p>
      <div className="flex space-x-2">
        <button
          onClick={() => setIsEditing(true)}
          className="px-3 py-1 bg-blue-500 text-white rounded hover:bg-blue-600 transition"
        >
          Редактировать
        </button>
        <button
          onClick={handleDelete}
          className="px-3 py-1 bg-red-500 text-white rounded hover:bg-red-600 transition"
        >
          Удалить
        </button>
      </div>
    </div>
  );
};

export default PostItem;
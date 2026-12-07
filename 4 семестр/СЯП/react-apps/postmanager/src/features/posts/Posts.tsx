import React, { useEffect } from 'react';
import { useAppDispatch, useAppSelector } from '../../app/store';
import { fetchPostsAsync } from './postsSlice';
import PostItem from '../../components/PostItem';
import PostForm from '../../components/PostForm';

const Posts = () => {
  const dispatch = useAppDispatch();
  const { posts, error } = useAppSelector((state) => state.posts);

  useEffect(() => {
    dispatch(fetchPostsAsync());
  }, [dispatch]);



  
  if (error) {
    return (
      <div className="p-4 text-red-600">
        Ошибка: {error}
      </div>
    );
  }

  return (
    <div className="container mx-auto p-4">
      
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div className="bg-white p-4 rounded shadow">
          <h2 className="text-lg font-semibold mb-3">Новый пост</h2>
          <PostForm />
        </div>
        
        <div className="bg-white p-4 rounded shadow">
          <h2 className="text-lg font-semibold mb-3">Все посты</h2>
          {posts.length > 0 ? (
            <div className="space-y-3">
              {posts.map(post => <PostItem key={post.id} post={post} />)}
            </div>
          ) : (
            <p className="text-gray-500">Ещё нет постов</p>
          )}
        </div>
      </div>
    </div>
  );
};

export default Posts;
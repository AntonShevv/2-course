import { createAsyncThunk, createSlice, PayloadAction } from '@reduxjs/toolkit';
import { Post, NewPost, fetchPosts, createPost, updatePost, deletePost } from './postsAPI';

interface PostsState {
  posts: Post[];
  status: 'idle' | 'loading' | 'failed';
  error: string | null;
}

const initialState: PostsState = {
  posts: [],
  status: 'idle',
  error: null,
};

export const fetchPostsAsync = createAsyncThunk(
  'posts/fetchPosts',
  async () => {
    return await fetchPosts();
  }
);

export const addPostAsync = createAsyncThunk(
  'posts/addPost',
  async (post: NewPost) => {
    return await createPost(post);
  }
);

export const updatePostAsync = createAsyncThunk(
  'posts/updatePost',
  async (post: Post) => {
    return await updatePost(post);
  }
);

export const deletePostAsync = createAsyncThunk(
  'posts/deletePost',
  async (id: number) => {
    await deletePost(id);
    return id;
  }
);

const postsSlice = createSlice({
  name: 'posts',
  initialState,
  reducers: {},
  extraReducers: (builder) => {
    builder
      .addCase(fetchPostsAsync.pending, (state) => {
        state.status = 'loading';
      })
      .addCase(fetchPostsAsync.fulfilled, (state, action: PayloadAction<Post[]>) => {
        state.status = 'idle';
        state.posts = action.payload;
      })
      .addCase(fetchPostsAsync.rejected, (state, action) => {
        state.status = 'failed';
        state.error = action.error.message || 'Ошибка фетча постов';
      })

      .addCase(addPostAsync.pending, (state) => {
        state.status = 'loading';
      })
      .addCase(addPostAsync.fulfilled, (state, action: PayloadAction<Post>) => {
        state.status = 'idle';
        state.posts.unshift(action.payload);
      })
      .addCase(addPostAsync.rejected, (state, action) => {
        state.status = 'failed';
        state.error = action.error.message || 'Ошибка добавления';
      })
      
      .addCase(updatePostAsync.pending, (state) => {
        state.status = 'loading';
      })
      .addCase(updatePostAsync.fulfilled, (state, action: PayloadAction<Post>) => {
        state.status = 'idle';
        const index = state.posts.findIndex(post => post.id === action.payload.id);
        if (index !== -1) {
          state.posts[index] = action.payload;
        }
      })
      .addCase(updatePostAsync.rejected, (state, action) => {
        state.status = 'failed';
        state.error = action.error.message || 'Ошибка обновления поста';
      })
      
      .addCase(deletePostAsync.pending, (state) => {
        state.status = 'loading';
      })
      .addCase(deletePostAsync.fulfilled, (state, action: PayloadAction<number>) => {
        state.status = 'idle';
        state.posts = state.posts.filter(post => post.id !== action.payload);
      })
      .addCase(deletePostAsync.rejected, (state, action) => {
        state.status = 'failed';
        state.error = action.error.message || 'Ошибка удаления поста';
      });
  },
});

export default postsSlice.reducer;
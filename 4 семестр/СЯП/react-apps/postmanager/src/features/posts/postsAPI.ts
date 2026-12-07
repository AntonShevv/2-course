import axios from "axios";

export interface Post {
  userId: number;
  id: number;
  title: string;
  body: string;
}

export interface NewPost {
  userId: number;
  title: string;
  body: string;
}

export async function fetchPosts(): Promise<Post[]> {
  const response = await axios.get<Post[]>("https://jsonplaceholder.typicode.com/posts");
  return response.data;
}

export async function createPost(post: NewPost): Promise<Post> {
  const response = await axios.post<Post>("https://jsonplaceholder.typicode.com/posts", post);
  return response.data;
}


export async function updatePost(post: Post): Promise<Post> {
  const url = `https://jsonplaceholder.typicode.com/posts/${post.id}`;
  const response = await axios.put<Post>(url, post);
  return response.data;
}

export async function deletePost(id: number): Promise<void> {
  await axios.delete(`https://jsonplaceholder.typicode.com/posts/${id}`);
}
function registerUser(name: string, email: string, password: string): string | null {
  const users: { name: string; email: string; password: string }[] =
    JSON.parse(localStorage.getItem('users') || '[]');

  const existing = users.find((u: any) => u.email === email);
  if (existing) return 'Пользователь с таким email уже существует';

  users.push({ name, email, password });
  localStorage.setItem('users', JSON.stringify(users));
  return null;
}
export default registerUser;
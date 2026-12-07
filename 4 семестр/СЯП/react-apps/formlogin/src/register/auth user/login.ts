function loginUser(email: string, password: string): boolean {
  const users: { email: string; password: string }[] =
    JSON.parse(localStorage.getItem('users') || '[]');

  return users.some((user) => user.email === email && user.password === password);
}

export default loginUser;
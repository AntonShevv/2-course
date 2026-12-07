import { useState } from "react";
import validatePassword from "../validate/validatePassword";
import validateEmail from "../validate/validateEmail";
import loginUser from "../register/auth user/login";
import { Link } from 'react-router-dom';

function FormLogin() {
  const [email, setEmail] = useState('');
  const [emailError, setEmailError] = useState('');
  const [password, setPassword] = useState('');
  const [passwordError, setPasswordError] = useState('');


  function handleInputChange(event: any): void {
    const { name, type, value } = event.target;
    if (type === 'email') {
      setEmail(value);
      const error: string = validateEmail(value);
      setEmailError(error);
      
    } else if (name === 'password') {
      setPassword(value);
      const error: string = validatePassword(value);
      setPasswordError(error);
    }
  };

  function handleSubmit(event: any): void {
    event.preventDefault();

    const emailErr: string = validateEmail(email);
    const passErr: string = validatePassword(password);

    setEmailError(emailErr);
    setPasswordError(passErr);

    if (passErr || emailErr) {
      return;
    }
    const success = loginUser(email, password);

    if (success) {
      alert("Успешный вход!");
    } else {
      alert("Неверный email или пароль");
    }
  }



  return (
    <div className="flex items-center justify-center min-h-screen bg-gray-100 ">
      <form
        onSubmit={handleSubmit}
        className="bg-teal-200 w-full max-w-md p-6 rounded-lg shadow-md space-y-4"
      >
        <div>
          <label className="block mb-1 text-sm font-medium text-gray-700">
            Адрес электронной почты:
            {emailError && <p className="text-red-600 text-sm mt-1">{emailError}</p>}
            <input
              name="email"
              type="email"
              value={email}
              onChange={handleInputChange}
             
              placeholder="test@gmail.com"
              className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-teal-700"
            />
          </label>

        </div>

        <div>
          <label className="block mb-1 text-sm font-medium text-gray-700">
            Пароль:
            {passwordError && <p className="text-red-600 text-sm mt-1">{passwordError}</p>}
            <input
              name="password"
              type="password"
              value={password}
              onChange={handleInputChange}
            
              placeholder="Не менее 8 символов, с цифрой и буквами"
              className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-teal-700"
            />
          </label>

        </div>

        <button
          type="submit"
          className="w-full bg-teal-900 text-white py-2 rounded-md hover:bg-teal-600 transition"
        >
          Войти
        </button>
        <div className="flex justify-between text-sm mt-4">
          <Link to="/sign-up" className="text-blue-600 hover:underline">
            Перейти к регистрации
          </Link>
          <Link to="/reset-password" className="text-blue-600 hover:underline">
            Забыли пароль?
          </Link>
        </div>
      </form>
    </div>


  );



}

export default FormLogin;
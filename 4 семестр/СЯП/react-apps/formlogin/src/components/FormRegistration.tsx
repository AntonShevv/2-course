import { useState } from "react";
import validateName from "../validate/validateName";
import validatePassword from "../validate/validatePassword";
import validatePasswordConfirm from "../validate/validatePasswordConfirm";
import validateEmail from "../validate/validateEmail";
import registerUser from "../register/auth user/register";
import { Link } from 'react-router-dom';

function FormRegistration() {
  const [nameValue, setNameValue] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [passwordConfirm, setPasswordConfirm] = useState('');
  const [nameError, setNameError] = useState('');
  const [emailError, setEmailError] = useState('');
  const [passwordError, setPasswordError] = useState('');
  const [passwordConfirmError, setPasswordConfirmError] = useState('');

  function handleInputChange(event: any): void {
    const { name, value } = event.target;

    if (name === 'name') {
      setNameValue(value);
      const error: string = validateName(value);
      setNameError(error);

    } else if (name === 'email') {
      setEmail(value);
      const error: string = validateEmail(value);
      setEmailError(error);

    } else if (name === 'password') {
      setPassword(value);
      const error: string = validatePassword(value);
      setPasswordError(error);
      const confirmError: string = validatePasswordConfirm(value, passwordConfirm);
      setPasswordConfirmError(confirmError);

    } else if (name === 'passwordConfirm') {
      setPasswordConfirm(value);
      const error: string = validatePasswordConfirm(password, value);
      setPasswordConfirmError(error);
    }
  };


  function handleSubmit(event: any): void {
    event.preventDefault();

    const nameErr: string = validateName(nameValue);
    const emailErr: string = validateEmail(email);
    const passErr: string = validatePassword(password);
    const confirmErr: string = validatePasswordConfirm(password, passwordConfirm);

    setNameError(nameErr);
    setEmailError(emailErr);
    setPasswordError(passErr);
    setPasswordConfirmError(confirmErr);

    if (nameErr || passErr || confirmErr) {
      return;
    }
    const error = registerUser(nameValue, email, password);
    if (error) {
      alert(error);
    } else {
      alert("Вы успешно зарегистрировались!");
    }

  };



  return (
    <div className="flex items-center justify-center min-h-screen bg-gray-100">

      <form
        onSubmit={handleSubmit}
        className="bg-teal-200 w-full max-w-md p-6 rounded-lg shadow-md space-y-4"
      >
        <div>
          <label className="block mb-1 text-sm font-medium text-gray-700">
            Имя:
            {nameError && <p className="text-red-600 text-sm mt-1">{nameError}</p>}
            <input
              name="name"
              type="text"
              value={nameValue}
              onChange={handleInputChange}
              placeholder="Введите ваше имя (только буквы, 2-50 символов)"
              className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-teal-500"
            />
          </label>

        </div>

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
              className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-teal-500"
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
              className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-teal-500"
            />
          </label>

        </div>

        <div>
          <label className="block mb-1 text-sm font-medium text-gray-700">
            Подтверждение пароля:
            {passwordConfirmError && <p className="text-red-600 text-sm mt-1">{passwordConfirmError}</p>}
            <input
              name="passwordConfirm"
              type="password"
              value={passwordConfirm}
              onChange={handleInputChange}
              placeholder="Повторите ваш пароль"
              className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-teal-500"
            />
          </label>

        </div>

        <button
          type="submit"
          className="w-full bg-teal-900 text-white py-2 rounded-md hover:bg-teal-800 transition"
        >
          Зарегистрироваться
        </button>
        <div className="text-center text-sm mt-4">
          <Link to="/sign-in" className="text-blue-600 hover:underline">
            Уже зарегистрированы? Перейти к входу
          </Link>
        </div>
      </form>

    </div>

  );

}

export default FormRegistration;
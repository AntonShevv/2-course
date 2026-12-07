import { useState } from "react";
import { Link } from 'react-router-dom';
import validateEmail from "../validate/validateEmail";

function FormRecover() {
  const [email, setEmail] = useState('');
  const [emailError, setEmailError] = useState('');

  function handleInputChange(event: any): void {
    const { type, value } = event.target;
    if (type === 'email') {
      setEmail(value);
      const error: string = validateEmail(value);
      setEmailError(error);
    }
  };

  function handleSubmit(event: any): void {
    event.preventDefault();
    const emailErr: string = validateEmail(email);

    setEmailError(emailErr);

    if (emailErr) {
      return;
    }
    alert(`Электронная почта: ${email}\nВаш новый пароль - aeqEqwrw2`);

  };

  return (
    <div className="flex items-center justify-center min-h-screen bg-gray-100">
      <form
        onSubmit={handleSubmit}
        className="bg-teal-200 w-full max-w-md p-6 rounded-lg shadow-md space-y-4"
      >
        <div>
          <label className="block mb-1 text-sm font-medium text-gray-700">
            Введите адрес электронной почты:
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

        <button
          type="submit"
          className="w-full bg-teal-900 text-white py-2 rounded-md hover:bg-teal-700 transition"
        >
          Восстановить пароль
        </button>
        <div className="text-center text-sm mt-4">
          <Link to="/sign-in" className="text-blue-600 hover:underline">
            Перейти к входу
          </Link>
        </div>

      </form>
    </div>

  );



}

export default FormRecover;
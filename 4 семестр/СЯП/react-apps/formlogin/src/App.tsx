import './index.css';
import { BrowserRouter, Routes, Route, Link } from 'react-router-dom';
import FormRegistration from './components/FormRegistration';
import FormLogin from './components/FormLogin';
import FormRecover from './components/FormRecover';

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={
          <nav>
          <Link to="/sign-up">Регистрация</Link> {' '}
          <Link to="/sign-in">Авторизация</Link> {' '}
          <Link to="/reset-password">Забыли пароль?</Link>
        </nav>} />
        <Route path="/sign-up" element={<FormRegistration />} />
        <Route path="/sign-in" element={<FormLogin />} />
        <Route path="/reset-password" element={<FormRecover />} />
      </Routes>
    </BrowserRouter>
  );
}

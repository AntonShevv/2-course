function validatePassword(password: string): string {
    if(password.length === 0) {
        return 'Пароль обязателен';
    }
    
    if (password.length < 8) {
        return "Длина пароля должна быть от 8 символов";
    }

    if (password.includes(' ')) {
        return "Пароль не должен содержать пробелы";
    }

    const hasUpper: boolean = /[A-ZА-Я]/.test(password);
    const hasLower: boolean = /[a-zа-я]/.test(password);
    const hasDigit: boolean = /[0-9]/.test(password);

    if (!hasUpper) {
        return "Пароль должен содержать хотя бы одну заглавную букву";
    }
    if (!hasLower) {
        return "Пароль должен содержать хотя бы одну строчную букву";
    }
    if (!hasDigit) {
        return "Пароль должен содержать хотя бы одну цифру";
    }

    return '';
}

export default validatePassword;

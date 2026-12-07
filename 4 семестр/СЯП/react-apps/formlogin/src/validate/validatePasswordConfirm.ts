function validatePasswordConfirm(password: string, passwordConfirm: string): string {
    if(passwordConfirm.length === 0 ) {
        return 'Подтверждения пароля обязателено'
    }
    if (password !== passwordConfirm) {
        return "Пароли не совпадают";
    }
    return '';
}

export default validatePasswordConfirm;
function validateEmail(email: string): string {
    if (email.length === 0) {
        return 'Адрес электронной почты обязательно';
    }

    return '';
}


export default validateEmail;
